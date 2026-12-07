using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.DTO.Compensation
{
    public class UpdateCompensationValueDTO
    {
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }

        public string? Bodypart { get; set; }
        public string? CompensationType { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }
    }
}
