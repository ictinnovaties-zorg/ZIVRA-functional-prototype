using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class GlobalSettings
    {
        [Key]
        public string TherapistId { get; set; }
        public int GlobalCompensationThresholdYellow { get; set; }
        public int GlobalCompensationThresholdRed { get; set; }
        public virtual User Therapist { get; set; }
    }
}
