using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Motion;
using ZivraPlatformAPI.Utils;

namespace ZivraPlatformAPI.Services.Motion.MotionAnalyzers
{
    public class RangeOfMotion : IMotionAnalyzer
    {
        public float Analyze(List<int> boneIndexes, List<float> frame, BvhFileHeader header)
        {
            int index = boneIndexes[0];
            return frame[index];
        }
    }
}
