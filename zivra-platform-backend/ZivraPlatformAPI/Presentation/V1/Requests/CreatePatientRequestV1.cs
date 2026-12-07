using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public class CreatePatientRequestV1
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
