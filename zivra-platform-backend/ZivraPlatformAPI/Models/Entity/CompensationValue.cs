using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Hl7.Fhir.Model;

namespace ZivraPlatformAPI.Models.Entity
{
    public class CompensationValue
    {
        public int Id { get; set; }

        [Required]
        public int GameMetricValueId { get; set; }
        [Required]
        public DateTime? StartDateTime { get; set; }
        [Required]
        public DateTime? EndDateTime { get; set; }
        [Required]
        public int BodypartId { get; set; }
        [Required]
        public int CompensationTypeId { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

        [JsonIgnore]
        public GameMetricValue GameMetricValue { get; set; }
        public BodypartDefinition Bodypart { get; set; }

        public CompensationTypeDefinition CompensationType { get; set; }


    }
}
