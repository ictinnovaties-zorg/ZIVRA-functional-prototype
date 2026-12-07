using System.ComponentModel.DataAnnotations;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;

namespace ZivraPlatformAPI.Models.DTO.Game
{
    public class StartGameDTO
    {
        // Properties to start game
        public int gameid { get; set; }
        [MaxLength(50)]
        public string? Category { get; set; }
        [MaxLength(50)]
        public string? Code { get; set; }
        [MaxLength(50)]
        public string? Device { get; set; }
        [MaxLength(50)]
        public string? BodySite { get; set; }


        // Properties to create game
        [MaxLength(255)]
        public string? GameName { get; set; }
        [MaxLength(255)]
        public string? Publisher { get; set; }
        public string? LowReferenceValue { get; set; }
        public string? LowReferenceValueUnit { get; set; }
        public string? HighReferenceValue { get; set; }
        public string? HighReferenceValueUnit { get; set; }
        public List<MetricDefinition> MetricDefinitions { get; set; } = new List<MetricDefinition>();
        public List<TrackedBone> TrackedBones { get; set; } = new List<TrackedBone>();

    }

    public class MetricDefinition
    {
        public string Name { get; set; }
        public MetricType Type { get; set; }
    }

    public class TrackedBone
    {
        public string? InGameBoneName { get; set; }
        public string? StandardizedBoneName { get; set; }
    }
}
