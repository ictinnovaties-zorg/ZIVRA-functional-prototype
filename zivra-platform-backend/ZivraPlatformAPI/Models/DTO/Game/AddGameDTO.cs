using System.ComponentModel.DataAnnotations;
using ZivraPlatformAPI.Models.Enum;

namespace ZivraPlatformAPI.Models.DTO.Game
{
    public class AddGameDTO
    {
        [MaxLength(255)]
        public string GameName { get; set; }

        [MaxLength(255)]
        public string Publisher { get; set; }

        public string LowReferenceValue { get; set; }
        public string LowReferenceValueUnit { get; set; }
        public string HighReferenceValue { get; set; }
        public string HighReferenceValueUnit { get; set; }

        public List<MetricDefinitionDTO> MetricDefinitions { get; set; } = new List<MetricDefinitionDTO>();
        public List<TrackedBoneDTO> TrackedBones { get; set; } = new List<TrackedBoneDTO>();
    }

    public class MetricDefinitionDTO
    {
        public string Name { get; set; }
        public MetricType Type { get; set; }
    }

    public class TrackedBoneDTO
    {
        public string InGameBoneName { get; set; }
        public string StandardizedBoneName { get; set; }
    }
}
