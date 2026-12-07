using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Models.DTO.Settings;

namespace ZivraPlatformAPI.Presentation.V1.Controllers.Setting
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class SettingController : Controller
    {
        private readonly SettingManager _settingManager;
        public SettingController(SettingManager settingManager)
        {
            _settingManager = settingManager;
        }

        [HttpGet("patients/{patientId}")]
        [Authorize(Roles = "Therapist,Patient")]
        public async Task<ActionResult<PatientSettingsDto>> GetPatientSettings(string patientId)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
                return Unauthorized();
            var settings = await _settingManager.GetPatientSettingsAsync(patientId, therapistId);

            if (settings == null)
                return NotFound();

            var dto = new PatientSettingsDto
            {
                PatientSettingsId = settings.Id,
                UserId = settings.UserId,
                TherapistId = settings.TherapistId,
                AffectedSideId = settings.AffectedSideId,
                AffectedSideDefinition = settings.AffectedSide?.Side,
                CompensationThresholdYellow = settings.CompensationThresholdYellow,
                YellowCompensationUsesGlobal = settings.YellowCompensationUsesGlobal,
                CompensationThresholdRed = settings.CompensationThresholdRed,
                RedCompensationUsesGlobal = settings.RedCompensationUsesGlobal,
                ShowLogs = settings.ShowLogs
            };

            return Ok(dto);
        }

        [HttpGet("GetAffectedSideDefinitions")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<List<AffectedSideDTO>>> GetAffectedSideDefinitions()
        {
            var affectedSides = await _settingManager.GetAffectedSideDefinitionsAsync();
            return Ok(affectedSides);
        }

        [HttpPost("patients/{patientId}")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<PatientSettingsDto>> CreateOrUpdatePatientSettings(string patientId, [FromBody] CreatePatientSettingsDto dto)
        {
            var settings = await _settingManager.CreateOrUpdatePatientSettingsAsync(patientId, dto);

            var responseDto = new PatientSettingsDto
            {
                PatientSettingsId = settings.Id,
                UserId = settings.UserId,
                TherapistId = settings.TherapistId,
                AffectedSideId = settings.AffectedSideId,
                CompensationThresholdYellow = settings.CompensationThresholdYellow,
                YellowCompensationUsesGlobal = settings.YellowCompensationUsesGlobal,
                CompensationThresholdRed = settings.CompensationThresholdRed,
                RedCompensationUsesGlobal = settings.RedCompensationUsesGlobal,
                ShowLogs = settings.ShowLogs
            };

            return CreatedAtAction(nameof(GetPatientSettings), new { patientId }, responseDto);
        }

        [HttpGet("GetGlobalSettings")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<GlobalSettingsDTO>> GetGlobalSettings()
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
                return Unauthorized();

            var globalSettings = await _settingManager.GetGlobalSettingsByTherapistIdAsync(therapistId);

            if (globalSettings == null)
                return NotFound();

            var dto = new GlobalSettingsDTO
            {
                TherapistId = globalSettings.TherapistId,
                GlobalCompensationThresholdYellow = globalSettings.GlobalCompensationThresholdYellow,
                GlobalCompensationThresholdRed = globalSettings.GlobalCompensationThresholdRed
            };

            return Ok(dto);
        }

        [HttpPut("UpdateGlobalSettings")]
        [Authorize(Roles = "Therapist")]
        public async Task<ActionResult<GlobalSettingsDTO>> UpdateGlobalSettings([FromBody] UpdateGlobalSettingsDTO dto)
        {
            var therapistId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(therapistId))
                return Unauthorized();

            var globalSettings = await _settingManager.UpdateGlobalSettingsAsync(therapistId, dto);

            var responseDto = new GlobalSettingsDTO
            {
                TherapistId = globalSettings.TherapistId,
                GlobalCompensationThresholdYellow = globalSettings.GlobalCompensationThresholdYellow,
                GlobalCompensationThresholdRed = globalSettings.GlobalCompensationThresholdRed
            };

            return Ok(responseDto);
        }
    }
}
