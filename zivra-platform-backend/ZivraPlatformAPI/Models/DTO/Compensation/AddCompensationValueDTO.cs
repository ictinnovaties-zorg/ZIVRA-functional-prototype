using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.DTO.Compensation
{

    public class AddCompensationValueDTO
    {
        public required DateTime StartDateTime { get; set; }
        public required DateTime EndDateTime { get; set; }
        public required string Bodypart { get; set; }
        public required string CompensationType { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

    }
}
