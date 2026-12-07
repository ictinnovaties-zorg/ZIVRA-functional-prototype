using Hl7.Fhir.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Services.Mappers;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class PatientSessionController : ControllerBase
    {
        private readonly IBvhFileStorageService _bvhFileService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly SessionManager _sessionManager;
        private readonly ExerciseManager _exerciseManager;
        private readonly ObservationMapper _observationMapper;
        public PatientSessionController(UserManager<Models.Entity.User> userManager, IBvhFileStorageService bvhFileService, ApplicationDbContext context,
            ILogger<BvhFileController> logger,
            IMemoryCache memoryCache,
            SessionManager sessionManager,
            ExerciseManager exerciseManager,
            ObservationMapper observationMapper)

        {
            _logger = logger;
            _context = context;
            _bvhFileService = bvhFileService;
            _userManager = userManager;
            _sessionManager = sessionManager;
            _exerciseManager = exerciseManager;
            _observationMapper = observationMapper;
        }

        [HttpGet("GetAllSessionsFromPatient")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<List<Models.Entity.Session>>> GetAllSessionsFromPatient()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            List<Session> sessions = await _sessionManager.GetAllSessionsFromPatient(userIdClaim);
            return Ok(sessions);
        }

        [HttpGet("GetExercisesBySession/{sessionId}")]
        public async Task<ActionResult<List<Observation>>> GetExercisesBySession(int sessionId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            //Check if user has access to the session
            var session = await _sessionManager.GetSessionByIdAsync(sessionId);
            if (session == null)
            {
                return NotFound("Session not found.");
            }

            _logger.LogInformation("User ID from token: {UserId}", userIdClaim);
            _logger.LogInformation("Session patient ID: {PatientId}", session.Patient?.Id);
            _logger.LogInformation("Session therapist ID: {TherapistId}", session.Therapist?.Id);

            List<Models.Entity.Exercise> exercises = await _exerciseManager.GetExercisesBySessionId(sessionId);
            List<Observation> observations = new List<Observation>();
            foreach (var exercise in exercises)
            {
                Observation observation = new Observation();
                observation = _observationMapper.ExerciseToObservation(exercise, session);
                observations.Add(observation);
            }
            return Ok(observations);
        }
    }
}
