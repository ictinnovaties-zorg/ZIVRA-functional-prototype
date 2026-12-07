using System;
using System.Collections.Generic;
using System.Text;

namespace QSD_Client_plugin.Models.Dto
{
    public class GameDTO
    {
        public int GameId { get; set; }
        public string GameName { get; set; }
        public List<MetricDefinitionDTO> MetricDefinitions { get; set; }
    }

}
