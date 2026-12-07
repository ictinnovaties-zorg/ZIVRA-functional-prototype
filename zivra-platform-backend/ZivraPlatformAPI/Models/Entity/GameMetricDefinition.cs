using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ZivraPlatformAPI.Models.Enum;

namespace ZivraPlatformAPI.Models.Entity
{
    public class GameMetricDefinition
    {
        public int Id { get; set; }
        public Game Game { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty; // e.g., "reaction_time", "accuracy"

        [Required]
        public MetricType Type { get; set; } // Enum to define metric type (string, int, decimal, etc.)
    }
}
