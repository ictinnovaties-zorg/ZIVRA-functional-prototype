using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZivraPlatformAPI.Models.Entity
{
    public class GameMetricValue
    {
        public int Id { get; set; }

        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; }
        [Required]
        public GameMetricDefinition Metric { get; set; }

        [Required]
        public string Value { get; set; } = string.Empty;
    }
}
