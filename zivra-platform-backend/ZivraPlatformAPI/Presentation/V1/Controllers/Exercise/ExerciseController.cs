using Hl7.Fhir.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Services.AuthServices;
using ZivraPlatformAPI.Services.Mappers;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class ExerciseController : ControllerBase
    {
        private readonly ExerciseManager _exerciseManager;
        public ExerciseController(UserManager<Models.Entity.User> userManager, SignInManager<Models.Entity.User> signInManager, IConfiguration config,
            RoleManager<IdentityRole> roleManager, ExerciseManager exerciseManager)
        {
            _exerciseManager = exerciseManager;
        }

        [HttpGet("GetExerciseById/{id}")]
        [Authorize(Roles = "Therapist,Patient")]
        public async Task<IActionResult> GetExerciseById(int id)
        {
            var exercise = await _exerciseManager.GetExerciseByIdAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }

            string userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (exercise.Session.Patient.Id != userid && exercise.Session.Therapist.Id != userid)
            {
                return Forbid();
            }

            return Ok(exercise);
        }


        [HttpGet("GetExerciseByIdObservationFormat/{id}")]
        [Authorize(Roles = "Therapist,Patient")]

        public async Task<IActionResult> GetExerciseByIdObservationFormat(int id)
        {
            var exercise = await _exerciseManager.GetExerciseByIdAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }

            string userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (exercise.Session.Patient.Id != userid && exercise.Session.Therapist.Id != userid)
            {
                return Forbid();
            }

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise,exercise.Session);
            return Ok(observation);
        }
    }
}
