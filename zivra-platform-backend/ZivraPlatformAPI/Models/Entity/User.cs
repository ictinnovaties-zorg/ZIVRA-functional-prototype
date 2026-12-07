using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ZivraPlatformAPI.Models.Entity
{
    public class User:IdentityUser
    {
        public string? ExternalIdentifier { get; set; }
        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }
        public string? TherapistId { get; set; } // Foreign key property

        public bool IsTreatmentPaused { get; set; } = false;
        public User? Therapist { get; set; }
        public virtual PatientSettings PatientSettings { get; set; }
        public virtual GlobalSettings GlobalSettings { get; set; }
    }
}
