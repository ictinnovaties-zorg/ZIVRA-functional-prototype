namespace ZivraPlatformAPI.Models.DTO.Settings
{
    public class GlobalSettingsDTO
    {
        public string TherapistId { get; set; }
        public int GlobalCompensationThresholdYellow { get; set; }
        public int GlobalCompensationThresholdRed { get; set; }
    }
}
