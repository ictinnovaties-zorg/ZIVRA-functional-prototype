namespace ZivraPlatformAPI.Models.Motion
{
    public class MotionDataDTO
    {
        public float[] BvhFrame { get; set; }
        public List<MotionResult> Result { get; set; } = new List<MotionResult>();
    }
    public class MotionResult
    {
        //To calculate some motions multiple bones are needed but not always
        public List<string> BoneNames { get; set; } = new List<string>();
        public required string MotionType { get; set; }
        public float Value { get; set; }
    }
}
