using ZivraPlatformAPI.Models.DTO.Game;

namespace ZivraPlatformAPI.Models.DTO
{
    public class EndGameDTO
    {
        public required int ExerciseId { get; set; }
        public required string GeneralScore { get; set; }
        public List<GameMetricDTO> Metrics { get; set; }
    }
}
