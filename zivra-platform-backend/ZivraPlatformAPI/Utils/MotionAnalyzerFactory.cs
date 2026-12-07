using ZivraPlatformAPI.Services.Motion.MotionAnalyzers;

namespace ZivraPlatformAPI.Services.Motion
{
    public partial class BvhMotionAnalyseService
    {
        public class MotionAnalyzerFactory
        {
            private readonly Dictionary<string, IMotionAnalyzer> _analyzers = new();

            public MotionAnalyzerFactory()
            {
                // Register available analyzers here
                _analyzers["RangeOfMotion"] = new RangeOfMotion();
                //_analyzers["Pinch"] = new PinchAnalyzer();
            }

            public IMotionAnalyzer GetAnalyzer(string motionType)
            {
                if (_analyzers.TryGetValue(motionType, out var analyzer))
                {
                    return analyzer;
                }

                throw new ArgumentException($"No analyzer registered for motion type: {motionType}");
            }
        }

    }
}
