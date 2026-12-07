using System.Text.Json.Nodes;

namespace ZivraPlatformAPI.Models.DTO.Game
{
    public class TableBallDTO
    {
        public int GameId { get; set; }
        public string TherapistId { get; set; }

        public string GameData { get;set; }
    }
}
