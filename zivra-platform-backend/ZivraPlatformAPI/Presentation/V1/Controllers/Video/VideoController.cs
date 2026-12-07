using System.Security.Claims;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Interfaces.Services;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Presentation.V1.Responses;

namespace ZivraPlatformAPI.Presentation.V1.Controllers.Video
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly IVideoUploadService _videoUploadService;
        private readonly ILogger<VideoController> _logger;
        // Allowed valid video MIME types (e.g., MP4, WebM)
        private readonly string[] _allowedContentTypes = { "video/mp4", "video/webm" };
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        private readonly SessionManager _sessionManager;

        public VideoController(IVideoUploadService videoUploadService, ILogger<VideoController> logger, IConfiguration configuration, ApplicationDbContext dbContext, SessionManager sessionManager)
        {
            _videoUploadService = videoUploadService;
            _logger = logger;
            _configuration = configuration;
            _dbContext = dbContext;
            _sessionManager = sessionManager;
        }

        [HttpPost("upload-stream")]
        [DisableRequestSizeLimit] // Crucial for large video streams
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue, ValueLengthLimit = int.MaxValue)]
        public async Task<IActionResult> UploadVideo()
        {
            var request = HttpContext.Request;

            if (!request.HasFormContentType)
            {
                return BadRequest("Invalid content type. Expected a multipart form.");
            }

            var form = await request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded or file is empty.");
            }

            // Optional: validate content type to prevent uploading malicious files
            if (!_allowedContentTypes.Contains(file.ContentType))
            {
                return BadRequest($"Invalid file type '{file.ContentType}'. Allowed types: {string.Join(", ", _allowedContentTypes)}");
            }

            // Optional: validate extension as well
            var extension = Path.GetExtension(file.FileName)?.ToLower();
            if (extension != ".mp4" && extension != ".webm")
            {
                return BadRequest("Invalid file extension.");
            }

            try
            {
                // Note: The OpenReadStream() represents a stream from the incoming network payload
                using var stream = file.OpenReadStream();

                var fileName = $"{Guid.NewGuid()}{extension}";
                string blobUrl = await _videoUploadService.UploadVideoAsync(stream, fileName, file.ContentType);

                _logger.LogInformation("Video uploaded successfully. File Name: {FileName}, URL: {BlobUrl}", fileName, blobUrl);

                return Ok(new { Url = blobUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload video stream.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while uploading the file.");
            }
        }



        /// <summary>
        /// Getting the URL for a camera session recording video.
        /// </summary>
        /// <remarks>
        /// allows for getting th URL of the video after a camera tracking session recoridng.
        ///
        /// the endpoint may only be called with an session ID that has concluded.
        ///
        /// the endpoint may only be called by a therapist that is associated with the session's patient.
        /// </remarks>
        /// <response code="200">The video URL was retrieved successfully.</response>
        /// <response code="401">Unauthorized: Token missing or invalid.</response>
        /// <response code="404">The session was not found or there is no video associated with the session.</response>
        /// <response code="400">The file name is invalid.</response>
        [ProducesResponseType(typeof(GetVideoUrlResponseV1), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [HttpGet("Url/{sessionId}")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> GetVideoUrl(int sessionId)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "User ID not found in token"
                });
            }

            var session = await _sessionManager.GetSessionByIdAsync(sessionId);
            if(session is null)
            {
                return NotFound("Session not found");
            }

            if(session.Therapist.Id != userId)
            {
                return Forbid("You do not have permission to access this session's video");
            }

            var exercise = session.Exercises.FirstOrDefault();
            if(exercise is null)
            {
                return NotFound("No exercise found for this session");
            }

            if(string.IsNullOrEmpty(exercise.VideoIdentifier))
            {
                return NotFound("No video associated with this exercise");
            }

            var fileName = exercise.VideoIdentifier;
            if (fileName.Contains("..") || fileName.Contains("/"))
            {
                return BadRequest("Invalid file name");
            }

            var blobStorageEndpoint = _configuration["AZURE_STORAGE_BLOB_ENDPOINT"];

            var baseUrl = $"{blobStorageEndpoint}videos/{fileName}";

            var sasToken = _configuration["AZURE_STORAGE_READ_SAS_TOKEN"];

            if (string.IsNullOrWhiteSpace(sasToken))
                return StatusCode(500, "Missing SAS token configuration");

            var fullUrl = $"{baseUrl}?{sasToken}";

            return Ok(new GetVideoUrlResponseV1 { Url = fullUrl });
        }
    }
}
