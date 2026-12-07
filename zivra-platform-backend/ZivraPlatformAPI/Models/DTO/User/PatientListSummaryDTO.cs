using System.Text.Json.Serialization;

namespace ZivraPlatformAPI.Models.DTO.User
{
    public class PatientListSummaryDTO
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("isTreatmentPaused")]
        public bool IsTreatmentPaused { get; set; }

        [JsonPropertyName("sessions")]
        public List<SessionSummaryDTO> Sessions { get; set; }
    }

    public class SessionSummaryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("sessionStart")]
        public DateTime SessionStart { get; set; }

        [JsonPropertyName("game")]
        public GameSummaryDTO Game { get; set; }

        [JsonPropertyName("exercises")]
        public List<ExerciseSummaryDTO> Exercises { get; set; }
    }

    public class GameSummaryDTO
    {
        [JsonPropertyName("metricDefinitions")]
        public List<MetricDefinitionDto> MetricDefinitions { get; set; }
    }

    public class MetricDefinitionDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class ExerciseSummaryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("startDateTime")]
        public DateTime? StartDateTime { get; set; }

        [JsonPropertyName("endDateTime")]
        public DateTime? EndDateTime { get; set; }

        [JsonPropertyName("compensationValues")]
        public List<CompensationValueSummaryDTO> CompensationValues { get; set; }
    }

    public class CompensationValueSummaryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("startDateTime")]
        public DateTime? StartDateTime { get; set; }

        [JsonPropertyName("endDateTime")]
        public DateTime? EndDateTime { get; set; }

        [JsonPropertyName("bodyPart")]
        public string BodyPart { get; set; }

        [JsonPropertyName("compensationType")]
        public string CompensationType { get; set; }

        [JsonPropertyName("note")]
        public string Note { get; set; }
    }
}
