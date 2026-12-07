using _24s1_qsd_server.Exceptions.BvhFile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;
using System.Globalization;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Attributes;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class BvhFileController : Controller
    {
        private readonly IBvhFileStorageService _bvhFileService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private readonly ExerciseManager _exerciseManager;

        public BvhFileController(IBvhFileStorageService bvhFileService, ApplicationDbContext context,
            ILogger<BvhFileController> logger,
            IMemoryCache memoryCache,
            ExerciseManager exerciseManager)
        {
            _exerciseManager = exerciseManager;
            _logger = logger;
            _context = context;
            _bvhFileService = bvhFileService;
        }



        /// <summary>
        /// Create a BVH file and link it to an exercise.
        /// </summary>
        /// <remarks>
        /// This endpoint prepares the skeleton hierarchy.
        /// The system appends the MOTION metadata automatically.
        /// </remarks>
        /// <response code="200">Returns the unique Guid (bvhId) for the created file.</response>
        /// <response code="400">If FrameTime is invalid or the exercise already has a file.</response>
        /// <response code="404">If the specified ExerciseId does not exist.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [IncludeInZGDS("1.0")]
        [Tags("Movement Data")]
        [HttpPost("CreateBvhFileForExercise/")]
        [Authorize(Roles = "Patient")]
        public ActionResult<Guid> CreateBvhFileForExercise([FromBody] CreateBvhFileRequestV1 createBvhFileDTO)
        {

            string updatedBvhFileHeaderPortion = $"{createBvhFileDTO.BvhFileHeader}MOTION\nFrames: 0\nFrame Time: {createBvhFileDTO.FrameTime}";



            if (!decimal.TryParse(createBvhFileDTO.FrameTime, CultureInfo.InvariantCulture, out decimal frameTime) || frameTime <= 0)
            {
                return BadRequest("FrameTime must be a positive decimal.");
            }
            // Validate the ExerciseId
            var exercise = _context.Exercise.FirstOrDefault(e => e.Id == createBvhFileDTO.ExerciseId);
            if (exercise == null)
            {
                return NotFound($"Exercise with ID {createBvhFileDTO.ExerciseId} not found.");
            }
            // Ensure the Exercise does not already have a BvhIdentifier
            if (!string.IsNullOrEmpty(exercise.BvhIdentifier))
            {
                return BadRequest($"Exercise with ID {createBvhFileDTO.ExerciseId} already has a BvhIdentifier.");

            }

            BvhFile bvhFile = new BvhFileImplementation(new BvhFileHeader(updatedBvhFileHeaderPortion));
            Guid bvhId = _bvhFileService.Create(bvhFile);


            _exerciseManager.AddBvhIdentifierToExercise(createBvhFileDTO.ExerciseId, bvhId).Wait();

            _logger.LogInformation($"BvhFile with ID {bvhId} created and linked to Exercise with ID {createBvhFileDTO.ExerciseId}.");

            return Ok(new { bvhId });
        }

        /// <summary>
        /// Overwrite an existing BVH file with new content.
        /// </summary>
        /// <param name="guid">The Guid of the file to replace.</param>
        /// <param name="bvhFile">The complete raw BVH string.</param>
        [IncludeInZGDS("1.0")]
        [Tags("Movement Data")]
        [HttpPost("Update/{guid}")]
        public ActionResult Update(Guid guid, [FromBody] string bvhFile)
        {
            BvhFile file = BvhFileImplementation.FromFile(bvhFile);
            _bvhFileService.Update(guid, file);

            return Ok();
        }

        [HttpGet("GetAll/")]
        public ActionResult<IEnumerable<string>> GetAll()
        {
            return Ok(_bvhFileService.GetAll().Select(file => file.ToString()));
        }

        /// <summary>
        /// Retrieve the raw BVH string for a given Guid.
        /// </summary>
        /// <param name="guid"></param>
        /// <response code="200">Returns the raw BVH string.</response>
        /// <returns>string</returns>
        [HttpGet("GetSingle/{guid}")]
        [IncludeInZGDS("1.0")]
        [Tags("Movement Data")]
        [AllowAnonymous]
        public ActionResult<string> GetGuid(Guid guid)
        {
            BvhFile bvhFile = _bvhFileService.GetSingle(guid);
            string bvhFileStr = bvhFile.ToString();

            return Ok(bvhFileStr);
        }
    }
}
