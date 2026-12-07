using System;
using System.Collections.Generic;
using System.Text;
using QSD_Client_plugin.Enums;

namespace QSD_Client_plugin.Models.Dto
{
    /// <summary>
    /// This class represents the data transfer object for starting a game. 
    /// When a game does not exist yet it will be creating using the bottom properties.
    /// </summary>
    public class StartGameDTO
    {
        // Properties to start game
        public int GameId { get; set; }
        public string Category { get; set; }
        public string Code { get; set; }
        public string Device { get; set; }
        public string BodySite { get; set; }
        // Properties to add game 
        public string GameName { get; set; }
        public string Publisher { get; set; }
        public string LowReferenceValue { get; set; }
        public string LowReferenceValueUnit { get; set; }
        public string HighReferenceValue { get; set; }
        public string HighReferenceValueUnit { get; set; }
        public List<MetricDefinitionDTO> MetricDefinitions { get; set; } = new List<MetricDefinitionDTO>();
    }
    public class MetricDefinitionDTO
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public MetricType Type { get; set; }
    }


    /// <summary>
    /// This class represents a bone that is tracked in the game.
    ///</summary>
    public class TrackedBone
    {
        public string InGameBoneName { get; }
        public string StandardizedBoneName { get; }

        /// <summary>
        /// Constructor for the TrackedBone class.
        /// </summary>
        /// <param name="InGameBoneName">The name of the ingame object that gets tracked</param>
        /// <param name="StandardizedBoneName">The zivra standardized name of this bone</param>
        public TrackedBone(string InGameBoneName, BvhNames StandardizedBoneName)
        {
            this.InGameBoneName = InGameBoneName;
            this.StandardizedBoneName = StandardizedBoneName.ToString();
        }
    }


}
