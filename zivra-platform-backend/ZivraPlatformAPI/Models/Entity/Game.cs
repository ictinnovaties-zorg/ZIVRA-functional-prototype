using System.ComponentModel.DataAnnotations;
using ZivraPlatformAPI.Models.Enum;

namespace ZivraPlatformAPI.Models.Entity
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Publisher { get; set; }

        public GameStatus Status { get; set; } = GameStatus.Pending;

        public required string LowReferenceValue { get; set; }
        public required string LowReferenceValueUnit { get; set; }
        public required string HighReferenceValue { get; set; }
        public required string HighReferenceValueUnit { get; set; }

        public ICollection<GameMetricDefinition> MetricDefinitions { get; set; } = new List<GameMetricDefinition>();
        public ICollection<GameTrackedBone> TrackedBones { get; set; } = new List<GameTrackedBone>();

    }
}