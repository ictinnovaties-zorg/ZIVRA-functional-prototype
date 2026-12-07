using System.Text.Json.Nodes;

namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public class TableBallRequest
    {
        public int GameId { get; set; }
        public string TherapistId { get; set; }

        public string GameData { get;set; }
    }
}
