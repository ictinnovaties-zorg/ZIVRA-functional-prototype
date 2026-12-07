using System.ComponentModel.DataAnnotations;

namespace ZivraPlatformAPI.Presentation.V1.Responses
{
    public sealed record class SubmitCompensationValuesForLastSessionResponseV1
    {
        public int CompensationValuesAdded { get; set; }
        public string Message { get; set; } = "";
    }
}
