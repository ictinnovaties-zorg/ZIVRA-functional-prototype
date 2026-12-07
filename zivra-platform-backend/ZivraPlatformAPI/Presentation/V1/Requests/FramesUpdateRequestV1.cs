
namespace ZivraPlatformAPI.Presentation.V1.Requests
{
    public class FramesUpdateRequestV1
    {
        public Guid Id { get; set; }
        public float[] Frames { get; set; } = Array.Empty<float>();
        public List<MotionResult> Result = new List<MotionResult>();

    }

    public class MotionResult
    {
        public List<string> BoneNames { get; set; } = new List<string>();
        public required string MotionType { get; set; }
        public float Value { get; set; }
    }
}
