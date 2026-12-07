using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.DTO.User
{
    public class CreatePatientDTO
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [StringLength(100)]
        public string Clinic { get; set; }

        [Required]
        public int TherapistId { get; set; }
    }
}
