using Hl7.Fhir.Model;

namespace ZivraPlatformAPI.Models.Entity
{
    public class ExerciseDto
    {
        public int Id { get; set; }
        public string? Note { get; set; }
        public ObservationStatus Status { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string? BvhIdentifier { get; set; }
        public string? GeneralScore { get; set; }
        public List<GameMetricValueDto> Metrics { get; set; } = new();
    }

    public class GameMetricValueDto
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string MetricName { get; set; } = string.Empty;
    }

}
