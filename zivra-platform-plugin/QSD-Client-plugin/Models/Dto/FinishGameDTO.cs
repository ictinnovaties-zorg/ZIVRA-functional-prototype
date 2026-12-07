using System;
using System.Collections.Generic;
using System.Text;

namespace QSD_Client_plugin.Models.Dto
{
    public class FinishGameDTO
    {
        public int ExerciseId { get; set; }
        public  string GeneralScore { get; set; }
        public List<GameMetricDTO> Metrics { get; set; }
    }
}
