using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class PatientSettings
    {
        public int Id { get; set; }

        public string UserId { get; set; } 

        public string TherapistId { get; set; }

        public int CompensationThresholdYellow { get; set; }

        public bool YellowCompensationUsesGlobal { get; set; } = false;

        public int CompensationThresholdRed { get; set; }

        public bool RedCompensationUsesGlobal { get; set; }

        public int AffectedSideId { get; set; } 

        public bool ShowLogs { get; set; }

        public virtual User User { get; set; }
        public virtual User Therapist { get; set; }
        public virtual AffectedSideDefinition AffectedSide { get; set; }
    }
}
