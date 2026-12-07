namespace ZivraPlatformAPI.Models.DTO.Settings
{
     public class PatientSettingsDto
    {
        public int PatientSettingsId { get; set; }
        public string UserId { get; set; }
        public string TherapistId { get; set; }
        public int AffectedSideId { get; set; }
        public string AffectedSideDefinition { get; set; }
        public int CompensationThresholdYellow { get; set; }
        public bool YellowCompensationUsesGlobal { get; set; }
        public int CompensationThresholdRed { get; set; }
        public bool RedCompensationUsesGlobal { get; set; }
        public bool ShowLogs { get; set; }
    }
}
