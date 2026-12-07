using Hl7.Fhir.Model;
using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Models.Entity
{
    public class Exercise
    {
        public int Id { get; set; }

        public Session Session { get; set; }
        [MaxLength(1000)]
        public string? Note { get; set; }
        [Required]
        public ObservationStatus Status { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string? BvhIdentifier { get; set; }
        public string? VideoIdentifier { get; set; }
        public string? GeneralScore { get; set; }

        public ICollection<GameMetricValue> Metrics { get; set; } = new List<GameMetricValue>();

    }
}
