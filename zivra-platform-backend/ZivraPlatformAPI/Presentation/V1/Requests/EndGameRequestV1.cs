using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    /// <summary>
    /// The final request sent to ZIVRA platform when a game session concludes.
    /// </summary>
    public sealed record EndGameRequestV1
    {
        /// <summary>The Exercise ID received from the StartGame response.</summary>
        /// <example>452</example>
        [Range(1, int.MaxValue)]
        public required int ExerciseId { get; set; }

        /// <summary>A generalscore or performance rating during the game.</summary>
        /// <example>300</example>
        [Required]
        public required string GeneralScore { get; set; }

        /// <summary>A list of game metric values recorded during the session.</summary>
        [Required]
        [MinLength(1, ErrorMessage = "At least one metric must be provided.")]
        public List<GameMetricValueV1> Metrics { get; set; }
    }
}
