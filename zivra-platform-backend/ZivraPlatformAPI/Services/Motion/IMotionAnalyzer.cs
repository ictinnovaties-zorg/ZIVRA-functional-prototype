using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Motion;

namespace ZivraPlatformAPI.Services.Motion
{

        public interface IMotionAnalyzer
        {
            float Analyze(List<int> boneIndexes, List<float> frame, BvhFileHeader header);
        }
    
}
