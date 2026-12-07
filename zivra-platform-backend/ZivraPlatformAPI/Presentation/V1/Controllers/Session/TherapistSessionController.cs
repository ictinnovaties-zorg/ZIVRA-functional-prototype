using Hl7.Fhir.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO.User;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Services.Mappers;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class TherapistSessionController : ControllerBase
    {
        private readonly IBvhFileStorageService _bvhFileService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly SessionManager _sessionManager;
        private readonly ExerciseManager _exerciseManager;
        private readonly ObservationMapper _observationMapper;

        public TherapistSessionController(UserManager<Models.Entity.User> userManager,
            IBvhFileStorageService bvhFileService, ApplicationDbContext context,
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


        [HttpGet("GetAllSessionsFromTherapistsPatients")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<object>> GetAllSessionsFromTherapistsPatients(int page = 1, int limit = 5)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            List<Session> allSessions = await _sessionManager.GetAllSessionsFromTherapist(userIdClaim);

            var ordered = allSessions.OrderByDescending(s => s.SessionStart);

            var paginated = ordered
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();

            return Ok(new
            {
                total = allSessions.Count,
                data = paginated
            });
        }


        [HttpGet("GetAllSessionsFromPatient")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<List<Session>>> GetAllSessionsFromPatient(string patientId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            if (!checkIfTherapistHasAccesToPatient(userIdClaim, patientId))
            {
                return Unauthorized("Therapist does not have access to this patient.");
            }


            List<Session> sessions = await _sessionManager.GetAllSessionsFromPatient(patientId);
            return Ok(sessions);
        }

        [HttpGet("GetSessionFromPatient")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<Session>> GetSessionFromPatient(string patientId, int sessionId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            if (!checkIfTherapistHasAccesToPatient(userIdClaim, patientId))
            {
                return Unauthorized("Therapist does not have access to this patient.");
            }


            Session session = await _sessionManager.GetSessionByIdAsync(sessionId);
            if (session == null)
            {
                return NotFound("Session not found");
            }

            return Ok(session);
        }

        [HttpGet("GetExercisesBySession/{sessionId}")]
        [Authorize(Roles = "Therapist")]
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

            if (session.Therapist.Id != userIdClaim)
            {
                return Forbid("You do not have access to this session.");
            }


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


        [HttpGet("GetPatientListSummary")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> GetPatientListSummary([FromQuery] int? sessionLimit = null)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
            {
                return Unauthorized("User ID not found in token.");
            }

            //if no limit is provided, take all of them
            int limit = sessionLimit ?? int.MaxValue;

            var listData = await _context.User
                .Where(u => u.Therapist != null && u.Therapist.Id == therapistId)
                .Select(patient => new PatientListSummaryDTO
                {
                    Id = patient.Id,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    Email = patient.Email,
                    IsTreatmentPaused = patient.IsTreatmentPaused,

                    Sessions = _context.Session
                        .Where(s => s.Patient.Id == patient.Id)
                        .OrderByDescending(s => s.SessionStart)
                        .Take(limit)
                        .Select(session => new SessionSummaryDTO
                        {
                            Id = session.Id,
                            SessionStart = session.SessionStart,

                            Game = session.Game == null
                                ? null
                                : new GameSummaryDTO
                                {
                                    MetricDefinitions = session.Game.MetricDefinitions
                                        .Select(md => new MetricDefinitionDto { Name = md.Name })
                                        .ToList()
                                },

                            Exercises = _context.Exercise
                                .Where(e => e.Session.Id == session.Id)
                                .Select(exercise => new ExerciseSummaryDTO
                                {
                                    Id = exercise.Id,
                                    StartDateTime = exercise.StartDateTime,
                                    EndDateTime = exercise.EndDateTime,
                                    CompensationValues = _context.CompensationValue
                                        .Where(cv => cv.GameMetricValue.Exercise.Id == exercise.Id)
                                        .Select(cv => new CompensationValueSummaryDTO
                                        {
                                            Id = cv.Id,
                                            StartDateTime = cv.StartDateTime,
                                            EndDateTime = cv.EndDateTime,
                                            BodyPart = cv.Bodypart.Name,
                                            CompensationType = cv.CompensationType.Type,
                                            Note = cv.Note
                                        }).ToList()
                                }).ToList()
                        }).ToList()
                })
                .ToListAsync();

            return Ok(listData);
        }

        [NonAction]
        public bool checkIfTherapistHasAccesToPatient(string therapistId, string patientId)
        {
            var user = _context.User
                .Include(u => u.Therapist)
                .FirstOrDefault(u => u.Id == patientId);

            if (user == null)
            {
                return false;
            }

            if (user.Therapist != null && user.Therapist.Id == therapistId)
            {
                return true;
            }

            return false;
        }
    }
}
