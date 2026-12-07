using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZivraPlatformAPI.Interfaces.Services;
using ZivraPlatformAPI.Manager;

namespace ZivraPlatformAPI.Presentation.V1.Controllers.Video
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class VideoUploadController : ControllerBase
    {
        private readonly IVideoUploadService _videoUploadService;
        private readonly ExerciseManager _exerciseManager;

        public VideoUploadController(IVideoUploadService videoUploadService, ExerciseManager exerciseManager)
        {
            _videoUploadService = videoUploadService;
            _exerciseManager = exerciseManager;
        }

        [HttpPost("upload")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> UploadVideo([FromQuery] string timestamp)
        {
            if (!Request.ContentType?.StartsWith("video/") == true && !Request.ContentType?.StartsWith("application/octet-stream") == true)
            {
                return BadRequest("Invalid content type. Expected a video stream.");
            }
            if (string.IsNullOrEmpty(timestamp))
            {
                return BadRequest("Video start timestamp is a required parameter.");
            }

            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found in token.");
            }

            try
            {
                string fileName = $"{Guid.NewGuid()}_{timestamp}.mp4";
                string contentType = Request.ContentType ?? "video/mp4";

                // Read directly from Request.Body without buffering into memory
                string blobUri = await _videoUploadService.UploadVideoAsync(Request.Body, fileName, contentType);

                // Save the blobUri directly to the database linking to the last session of the patient
                await _exerciseManager.AddVideoUrlToLastPatientSessionAsync(userId, blobUri);

                return Ok(new { url = blobUri, startedAt = timestamp });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
