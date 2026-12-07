using Newtonsoft.Json;

namespace ZivraPlatformAPI.Models.External
{
    public class TableBallParsed
    {
        [JsonProperty("_root")]
        public TableBallRootStats Root { get; set; }
    }
}
