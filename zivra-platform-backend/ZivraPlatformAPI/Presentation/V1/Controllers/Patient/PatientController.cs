using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZivraPlatformAPI.Manager.Patient;
using ZivraPlatformAPI.Models.DTO.User;
using ZivraPlatformAPI.Presentation.V1.Requests;
using static NuGet.Packaging.PackagingConstants;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class PatientController : Controller
    {
        private readonly PatientManager _patientManager;

        public PatientController(PatientManager patientManager)
        {
            _patientManager = patientManager;
        }

        [HttpPost("AssignPatient")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> AssignPatient([FromBody] AssignPatientRequestV1 request)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
                return Unauthorized();

            var (success, errorMessage) = await _patientManager.AssignPatientToTherapist(request.Email, therapistId);
            if (!success)
                return BadRequest(errorMessage);

            // haal direct alle patiënten van deze therapeut op
            var filters = new PatientFilterDTO();
            var patients = await _patientManager.GetPatientsByTherapistId(therapistId, filters);

            return Ok(patients); // => Patient[] JSON
        }

        [HttpPost("UnassignPatient")]
        [Authorize(Roles = "Therapist")]

        public async Task<IActionResult> UnAssignPatientFromTherapist([FromBody] UnAssignPatientRequestV1 request)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
                return Unauthorized();

            var success = await _patientManager.RemovePatientFromTherapist(request.PatientId, therapistId);
            if(!success)
            {
                return BadRequest("Something went wrong. Either the patient doesnt exist or isnt assigned to you.");
            }
            var filters = new PatientFilterDTO();
            var patients = await _patientManager.GetPatientsByTherapistId(therapistId, filters);
            return Ok(patients);
        }


        [HttpGet("GetPatients")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> GetPatients([FromQuery] GetPatientsQueryRequestV1 patientsQueryRequest)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
            {
                return Unauthorized();
            }

            var filters = patientsQueryRequest.ToDTO();

            var patients = await _patientManager.GetPatientsByTherapistId(therapistId, filters);
            return Ok(patients);
        }

        [HttpPut("{id}/SetTreatmentStatus")]
        [Authorize(Roles = "Therapist")]
        public async Task<IActionResult> SetTreatmentStatus(string id, [FromBody] SetPatientTreatmentStatusRequestV1 request)
        {
            var paused = request.Status;
            var (success, message) = await _patientManager.SetTreatmentPaused(id, paused);

            if (!success)
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Unable to update treatment status",
                    detail: $"{message}",
                    instance: HttpContext.Request.Path
                );

            return Ok(new { message = message });
        }
    }
}
