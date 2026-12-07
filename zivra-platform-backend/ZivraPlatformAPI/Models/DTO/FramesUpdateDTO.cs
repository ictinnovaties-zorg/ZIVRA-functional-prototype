
using ZivraPlatformAPI.Models.Motion;

namespace ZivraPlatformAPI.Models.DTOs
{
    public class FramesUpdateDTO
    {
        public Guid Id { get; set; }
        public float[] Frames { get; set; } = Array.Empty<float>();
        public List<MotionResult> Result = new List<MotionResult>();

    }
}
