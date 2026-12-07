using Hl7.Fhir.Model;
using Hl7.Fhir.Model.CdsHooks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Security.Claims;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Models.External;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Presentation.V1.Mappers;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Services.Mappers;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Presentation.V1.Mappers;
using ZivraPlatformAPI.Attributes;
using ZivraPlatformAPI.Presentation.V1.Responses;
using Microsoft.AspNetCore.SignalR;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Presentation.V1.Hubs;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts.Events;
using ZivraPlatformAPI.Models.DTO.Compensation;
using ZivraPlatformAPI.Models.DTO.Game;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class GameSessionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly ExerciseManager _exerciseManager;
        private readonly GameMetricManager _gameMetricManager;
        private readonly GameManager _gameManager;
        private readonly SessionManager _sessionManager;
        private readonly IHubContext<SesssionEventsHubV1, ISessionClient> _sessionEventsHub;
        private readonly SettingManager _settingManager;


        public GameSessionController(UserManager<Models.Entity.User> userManager,
            ApplicationDbContext context,
            GameMetricManager gameMetricManager,
            ILogger<GameSessionController> logger,
            IMemoryCache memoryCache,
            SessionManager sessionManager,
            ExerciseManager exerciseManager, GameManager gameManager, IHubContext<SesssionEventsHubV1, ISessionClient> sessionEventHub, SettingManager? settingManager = null)

        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _exerciseManager = exerciseManager;
            _gameMetricManager = gameMetricManager;
            _sessionManager = sessionManager;
            _gameManager = gameManager;
            _sessionEventsHub = sessionEventHub;
            _settingManager = settingManager ?? new SettingManager(context);

        }

        /// <summary>
        /// Starting a new game session.
        /// </summary>
        /// <remarks>
        /// This is the first call a game should make.
        /// - If the Game ID is not provided, a 'Pending' game is automatically created for approval by a ZIVRA platform administrator.
        /// - If the game is 'Pending' or 'Rejected', the session will not start.
        /// - Requires a 'Patient' role JWT and an assigned therapist.
        /// </remarks>
        /// <param name="startGameRequest">Configuration for the session, including Game ID.</param>
        /// <response code="200">Session started successfully. Returns the Exercise ID used to stop the session.</response>
        /// <response code="400">Game is pending/rejected or user has no therapist assigned.</response>
        /// <response code="401">Unauthorized: Token missing or invalid.</response>
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [IncludeInZGDS("1.0")]
        [Tags("Sessions")]
        [HttpPost("StartGame")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<int>> StartGame([FromBody] StartGameRequestV1 startGameRequest)
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized("User ID not found in token");
            }


            var user = await getUser(userId);
            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            //TODO Make sure this is not based on id but gamename
            // Check if the game exists in the database
            var game = await _gameManager.GetGameByIdAsync(startGameRequest.gameid);

            if (game == null)
            {
                // If the game does not exist, create a new game with a pending status
                var newGame = startGameRequest.ToAddGameDTO();

                var addedGame = await _gameManager.AddGameAsync(newGame);
                _logger.LogInformation("New game created with ID {GameId} in pending status", addedGame.Id);

                return BadRequest("Game does not exist. A new game has been created with a pending status.");
            }

            // Check the status of the game
            if (game.Status == GameStatus.Rejected)
            {
                return BadRequest("The game has been rejected and cannot be started.");
            }

            if (game.Status == GameStatus.Pending)
            {
                return BadRequest("The game is pending approval and cannot be started.");
            }

            if (user.Therapist == null)
            {
                return BadRequest("User does not have a therapist assigned");
            }

            if (string.IsNullOrWhiteSpace(user.TherapistId))
            {
                return BadRequest("User therapist assignment is invalid");
            }

            var exercise = await _sessionManager.StartSessionAsync(user, game, startGameRequest.ToDTO());

            _logger.LogInformation("Game session started for user {UserId} with game {GameId}", userId,
                startGameRequest.gameid);

            var settings = await _settingManager.GetPatientSettingsAsync(userId, user.TherapistId);

            var affectedSide = settings.AffectedSide.Side.ToLower();
            if (string.IsNullOrWhiteSpace(affectedSide))
            {
                affectedSide = "both";
            }

            await _sessionEventsHub.Clients.User(userId)
                .SessionStarted(
                    new SessionStartedEventV1(AffectedSide: affectedSide)
                );
            return Ok(new { exercise.Id });
        }

         /// <summary>
        /// Getting the current state of the active session
        /// </summary>
        /// <remarks>
        /// Call this when needing the current state of the session.
        /// </remarks>
        /// <response code="200">Session status returned correctly.</response>
        /// <response code="401">Unahtorized</response>
        /// <response code="404">session not found.</response>
        [IncludeInZGDS("1.0")]
        [Tags("Sessions")]
        [HttpGet("GetActiveSessionState")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult> GetActiveSessionState()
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

            var session = await _context.Session
                .Include(s => s.Exercises)
                .Include(s => s.Patient)
                .Where(s => s.Patient.Id == userId)
                .OrderByDescending(s => s.SessionStart)
                .FirstOrDefaultAsync();


             if(session is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No Active Session",
                    Status = StatusCodes.Status404NotFound,
                    Detail = "No active session found for this patient"
                });
            }


            var SessionState = "";

            if (session.IsCompleted())
            {
                SessionState = "COMPLETED";
            }
            else
            {
                SessionState = "ONGOING";
            }

            return Ok(new { SessionState });
        }

        /// <summary>
        /// Finishing an active session and submitting game metrics.
        /// </summary>
        /// <remarks>
        /// Call this when the session finishes.
        /// It sets the exercise status to 'Final' and maps the provided metrics
        /// to the game's predefined metric definitions.
        /// </remarks>
        /// <param name="endGameRequest">The Exercise ID, final score, and metric list.</param>
        /// <response code="200">Session finished successfully.</response>
        /// <response code="404">Exercise ID not found.</response>
        [IncludeInZGDS("1.0")]
        [Tags("Sessions")]
        [HttpPost("EndGame")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult> EndGame(EndGameRequestV1 endGameRequest)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var exercise = await _exerciseManager.GetExerciseByIdAsync(endGameRequest.ExerciseId);
            if (exercise == null)
            {
                return NotFound($"Exercise with id: {endGameRequest.ExerciseId} was not found.");
            }

            exercise.GeneralScore = endGameRequest.GeneralScore;
            exercise.EndDateTime = DateTime.UtcNow;
            exercise.Status = ObservationStatus.Final;

            List<GameMetricDefinition> gameMetricDefinitions =
                await _gameMetricManager.GetMetricDefinitionsGame(exercise.Session.Game.Id);

            foreach (var metric in endGameRequest.Metrics)
            {
                foreach (var metricDefinition in gameMetricDefinitions)
                {
                    if (metricDefinition.Name.ToLower() == metric.MetricName.ToLower())
                    {
                        GameMetricValue gameMetricValue = new GameMetricValue
                        {
                            Exercise = exercise,
                            Metric = metricDefinition,
                            Value = metric.MetricValue
                        };
                        await _context.GameMetricValue.AddAsync(gameMetricValue);
                    }
                }
            }

            _context.SaveChanges();
            await _sessionEventsHub.Clients.User(userId)
                .SessionStopped(
                    new SessionStoppedEventV1()
                );
            return Ok();
        }

         /// <summary>
        /// Submitting compensation values for a completed game session.
        /// </summary>
        /// <remarks>
        /// allows an external system to submit compensation momenets that occurred during the session, after the session has concluded.
        ///
        /// The endpoint may only be called after a session has finished.
        ///
        /// Compensation values are linked to the last exercise perfoemd by the authenticated patient.
        /// </remarks>
        /// <response code="200">The compensatoin values were submitted successfully.</response>
        /// <response code="401">Unauthorized: Token missing or invalid.</response>
        /// <response code="404">The session for the authenticated patient was not found.</response>
        /// <response code="400">The session already has compensation values or is not completed yet.</response>
        [ProducesResponseType(typeof(SubmitCompensationValuesForLastSessionResponseV1), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [IncludeInZGDS("1.0")]
        [Tags("Sessions")]
        [HttpPost("SubmitCompensationValuesForSession")]
        [Authorize(Roles = "Patient")]
        public async Task<ActionResult<SubmitCompensationValuesForLastSessionResponseV1>> SubmitCompensationValuesForSession(SubmitCompensationValuesForLastSessionRequestV1 request)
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

            var session = await _context.Session
                .Include(s => s.Exercises)
                .Include(s => s.Patient)
                .Where(s => s.Patient.Id == userId)
                .OrderByDescending(s => s.SessionStart)
                .FirstOrDefaultAsync();

            if(session is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "No Active Session",
                    Status = StatusCodes.Status404NotFound,
                    Detail = "No active session found for this patient"
                });
            }

            var alreadyHasCompensationValues = await _context.GameMetricValue
                .Include(g => g.Metric)
                .Include(g => g.Exercise)
                .AnyAsync(g =>
                    g.Exercise.Session.Id == session.Id &&
                    g.Metric.Name == "Compensation"
                );

            if (alreadyHasCompensationValues)
             {
                return BadRequest(new ProblemDetails
                {
                    Title = "Session already has compensation values",
                    Detail = "This session already has compensation values recorded. Please do not send compensation moments for a session that already has them.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (!session.IsCompleted())
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Session Not Completed",
                    Detail = "The session is not completed yet. Please complete the session before sending any compensation moments.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var values = request.CompensationValues?.Select(v => new AddCompensationValueDTO
            {
                Bodypart = v.BodyPart,
                CompensationType = v.CompensationType,
                StartDateTime = v.StartDateTime,
                EndDateTime = v.EndDateTime,
                Note = v.Note
            })
            .ToList()
            ?? new List<AddCompensationValueDTO>();

            await _gameMetricManager.AddCompensationValuesAsync(session.Id, values);


            return Ok(new SubmitCompensationValuesForLastSessionResponseV1
            {
                CompensationValuesAdded = values.Count(),
                Message = "Compensation values have been added successfully."
            });
        }

        [HttpPost("TableBallJSON")]
        public async Task<IActionResult> TableBallJSON([FromBody] TableBallDTO tableBallData)

        {
            // HARDCODED PATIENT FOR NOW
            string hardcodedPatientId = "4c596661-d9c9-4823-8289-2f59abfbff7e";

            // 1. Therapist ophalen
            var therapist = await _userManager.FindByIdAsync(tableBallData.TherapistId);
            if (therapist == null)
                return NotFound("Therapist not found");

            bool isTherapist = await _userManager.IsInRoleAsync(therapist, "Therapist");
            if (!isTherapist)
                return Forbid("User is not a therapist");

            // 2. Patient ophalen (HARDCODED)
            var patient = await _userManager.FindByIdAsync(hardcodedPatientId);
            if (patient == null)
                return NotFound("Hardcoded patient not found");

            // 3. Game ophalen
            var game = await _gameManager.GetGameByIdAsync(tableBallData.GameId);
            if (game == null)
                return NotFound("Game not found");

            var session = new Session
            {
                Patient = patient,
                Therapist = therapist,
                Game = game,
                SessionStart = DateTime.UtcNow,
            };

            _context.Session.Add(session);
            await _context.SaveChangesAsync();
            TableBallParsed parsed = null;

            string raw = tableBallData.GameData;

            // raw JSON? → direct gebruiken
            if (raw.Trim().StartsWith("{"))
            {
                parsed = JsonConvert.DeserializeObject<TableBallParsed>(raw);
            }
            else
            {
                // escaped JSON
                string inner = JsonConvert.DeserializeObject<string>(raw);
                parsed = JsonConvert.DeserializeObject<TableBallParsed>(inner);
            }

            int hit = parsed?.Root?.Hit ?? 0;
            int miss = parsed?.Root?.Miss ?? 0;


            var exercise = new Models.Entity.Exercise
            {
                Session = session,
                StartDateTime = DateTime.UtcNow,
                Status = ObservationStatus.Registered
            };

            _context.Exercise.Add(exercise);
            await _context.SaveChangesAsync();

            // 2. Load metric definitions for this game
            var metricDefinitions = await _gameMetricManager.GetMetricDefinitionsGame(game.Id);
            Console.WriteLine("=== Metric Definitions for this game ===");
            foreach (var def in metricDefinitions)
            {
                Console.WriteLine($"'{def.Name}'");
            }

            // 3. Find hit/miss definitions
            var hitDef = metricDefinitions.FirstOrDefault(m => m.Name == "Table Ball Total Hits");
            var missDef = metricDefinitions.FirstOrDefault(m => m.Name == "Table Ball Total Misses");

            // 4. Insert metric values
            if (hitDef != null)
            {
                await _context.GameMetricValue.AddAsync(new Models.Entity.GameMetricValue
                {
                    Exercise = exercise,
                    Metric = hitDef,
                    Value = hit.ToString()
                });
            }

            if (missDef != null)
            {
                await _context.GameMetricValue.AddAsync(new Models.Entity.GameMetricValue
                {
                    Exercise = exercise,
                    Metric = missDef,
                    Value = miss.ToString()
                });
            }

            await _context.SaveChangesAsync();


            return Ok(new
            {
                SessionId = session.Id,
                Hits = hit,
                Miss = miss,
            });
        }

        private string SafeUnescape(string input)
        {
            input = input.Trim();

            // Als de string begint met { → het is direct JSON
            if (input.StartsWith("{"))
                return input;

            // Anders proberen we te unescapen
            try
            {
                return JsonConvert.DeserializeObject<string>(input);
            }
            catch
            {
                return input; // fallback
            }
        }

        private async Task<Models.Entity.User?> getUser(string userId) => await _userManager.Users
            .Include(u => u.Therapist)
            .FirstOrDefaultAsync(u => u.Id == userId);

        [HttpPost("AddGameMetricValue")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> AddGameMetricValue(int sessionId, GameMetricValueDto newGameMetricValue)
        {
            var exercises = await _exerciseManager.GetExercisesBySessionId(sessionId);
            var exercise = exercises.FirstOrDefault();

            if (exercise == null)
                throw new Exception($"No exercises found for session {sessionId}");

            var metricDefinition = exercise.Session.Game.MetricDefinitions
                .FirstOrDefault(def => def.Name == newGameMetricValue.MetricName);

            if (metricDefinition == null)
                throw new Exception($"Metric with name {newGameMetricValue.MetricName} not found");

            var existingMetric = exercise.Metrics
                .FirstOrDefault(m => m.Metric.Name == newGameMetricValue.MetricName);

            if (existingMetric != null)
            {
                existingMetric.Value = newGameMetricValue.Value;
            }
            else
            {
                var metricValue = new GameMetricValue
                {
                    Exercise = exercise,
                    Metric = metricDefinition,
                    Value = newGameMetricValue.Value
                };
                await _context.GameMetricValue.AddAsync(metricValue);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Retrieves all compensation values for a specific session.
        /// </summary>
        /// <remarks>
        /// Allows both therapists and patients to view the compensation moments
        /// from a given game session.
        /// </remarks>
        /// <param name="id">The ID of the session.</param>
        /// <response code="200">Successfully retrieved the list of compensation values.</response>

        [HttpGet("GetCompensationBySessionId/{id}")]
        [Authorize(Roles = "Therapist,Patient")]
        public async Task<IActionResult> GetCompensationBySessionId(int id)
        {
            List<Models.Entity.CompensationValue> compensationMoments =
                await _gameMetricManager.GetCompensationValuesBySessionIdAsync(id);

            return Ok(compensationMoments);
        }

        /// <summary>
        /// Adds a new compensation value to a session.
        /// </summary>
        /// <remarks>
        /// Used by therapists to record a patient's compensation during an exercise.
        /// Creates a 'Compensation' metric for the exercise if it does not already exist.
        /// </remarks>
        /// <param name="sessionId">The ID of the session where the compensation occurred.</param>
        /// <param name="newCompensationValue">Details of the compensation including body part, type, start/end time, and notes.</param>
        /// <response code="200">Compensation value added successfully.</response>
        /// <response code="400">Provided body part or compensation type is unknown.</response>

        [HttpPost("AddCompensationValue")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> AddCompensationValue(int sessionId, AddCompensationValueDTO newCompensationValue)
        {
            try
            {
                await _gameMetricManager.AddCompensationValueAsync(sessionId, newCompensationValue);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves the available compensation definitions.
        /// </summary>
        /// <remarks>
        /// Provides therapists with the valid lists of body parts and compensation types
        /// that can be assigned when adding a compensation value.
        /// </remarks>
        /// <response code="200">Successfully retrieved the definitions.</response>

        [HttpGet("GetCompensationDefinitions")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> GetCompensationDefinitions()
        {
            List<CompensationDefinitionsDTO> compensationDefinitions =
                [await _gameMetricManager.GetCompensationOptionsAsync()];

            return Ok(compensationDefinitions);
        }

        /// <summary>
        /// Deletes a specific compensation value.
        /// </summary>
        /// <remarks>
        /// Removes the recorded compensation value matching the provided ID from the database.
        /// </remarks>
        /// <param name="compensationValueId">The ID of the compensation value to delete.</param>
        /// <response code="204">Compensation value successfully deleted (No Content).</response>
        /// <response code="404">Compensation value ID not found.</response>

        [HttpDelete("{compensationValueId:int}")]
        public async Task<IActionResult> DeleteCompensationValue(int compensationValueId)
        {
            var deleted = await _gameMetricManager.DeleteCompensationValue(compensationValueId);
            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Updates an existing compensation value.
        /// </summary>
        /// <remarks>
        /// Used by therapists to modify the details (timing, body part, notes, etc.)
        /// of a previously recorded compensation value. Only updates fields that have changed.
        /// </remarks>
        /// <param name="compensationValueId">The ID of the compensation value to update.</param>
        /// <param name="updatedCompensationValue">The updated details of the compensation.</param>
        /// <response code="200">Compensation value updated successfully.</response>
        /// <response code="400">Provided body part or compensation type is unknown.</response>
        /// <response code="404">Compensation value ID not found.</response>

        [HttpPatch("ChangeCompensationValue/{compensationValueId}")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> ChangeCompensationValue(int compensationValueId, [FromBody] UpdateCompensationValueDTO updated)
        {
            try
            {
                await _gameMetricManager.UpdateCompensationValueAsync(compensationValueId, updated);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
