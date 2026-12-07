using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.Entity;

namespace Tests.MockData
{
    public static class GameSamples
    {
        public static Game GetBalloonGame()
        {
            return new Game
            {
                Id = 1,
                Name = "Balloon Popper",
                Publisher = "InMotionVR",
                LowReferenceValue = "10",
                HighReferenceValue = "20",
                LowReferenceValueUnit = "balloons popped",
                HighReferenceValueUnit = "balloons popped",
                MetricDefinitions = new List<GameMetricDefinition>
                {
                    new GameMetricDefinition
                    {
                        Name = "Balloons popped",
                        Type = ZivraPlatformAPI.Models.Enum.MetricType.Integer
                    }
                }
            };
        }
        public static Game GetCoffeeGame()
        {
            return new Game
            {
                Id = 1,
                Name = "CoffeeGame",
                Publisher = "InMotionVR",
                LowReferenceValue = "easy",
                HighReferenceValue = "hard",
                LowReferenceValueUnit = "easy",
                HighReferenceValueUnit = "hard",
                MetricDefinitions = new List<GameMetricDefinition>
                {
                    new GameMetricDefinition
                    {
                        Name = "coffees set",
                        Type = ZivraPlatformAPI.Models.Enum.MetricType.Integer
                    }
                }

            };
        }
    }
}
