namespace ZivraPlatformAPI.Models.DTO.Settings
{
    public class CreatePatientSettingsDto
    {
        public string UserId { get; set; }
        public string TherapistId { get; set; }
        public int AffectedSideId { get; set; }
        public int CompensationThresholdYellow { get; set; }
        public bool YellowCompensationUsesGlobal { get; set; }
        public int CompensationThresholdRed { get; set; }
        public bool RedCompensationUsesGlobal { get; set; }
        public bool ShowLogs { get; set; }
    }
}
