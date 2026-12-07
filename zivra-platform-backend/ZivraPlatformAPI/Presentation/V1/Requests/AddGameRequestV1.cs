using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public sealed record  class AddGameRequestV1
    {
        [MaxLength(255)]
        public string GameName { get; set; }

        [MaxLength(255)]
        public string Publisher { get; set; }

        public string LowReferenceValue { get; set; }
        public string LowReferenceValueUnit { get; set; }
        public string HighReferenceValue { get; set; }
        public string HighReferenceValueUnit { get; set; }

        public List<MetricDefinitionRequestV1> MetricDefinitions { get; set; } = new List<MetricDefinitionRequestV1>();
        public List<TrackedBoneRequestV1> TrackedBones { get; set; } = new List<TrackedBoneRequestV1>();
    }
}
