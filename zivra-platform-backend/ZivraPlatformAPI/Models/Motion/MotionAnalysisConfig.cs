namespace ZivraPlatformAPI.Models.Motion
{
    public class MotionAnalysisConfig
    {
        public string MotionType { get; set; }
        public List<BoneMotionAnalysis> Bones { get; set; } = new();
    }

    public class BoneMotionAnalysis
    {
        public string StandardizedBoneName { get; set; }
        public string BvhBoneName { get; set; }
        public char RotationAxis { get; set; }
        private int _bvhFileIndex;

        public int BvhFileIndex
        {
            get => _bvhFileIndex;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Index cannot be negative.");
                }
                _bvhFileIndex = value;
            }
        }

        public BoneMotionAnalysis() { }
        public BoneMotionAnalysis(string boneName, char rotationAxis)
        {
            if (string.IsNullOrEmpty(boneName))
            {
                throw new ArgumentException("Bone name cannot be null or empty.", nameof(boneName));
            }
            rotationAxis = rotationAxis.ToString().ToLower()[0];
            if (rotationAxis != 'x' && rotationAxis != 'y' && rotationAxis != 'z')
            {
                throw new ArgumentException("Rotation axis must be 'x', 'y', or 'z'. ", nameof(rotationAxis));
            }
            StandardizedBoneName = boneName;
            RotationAxis = rotationAxis;
        }

       

    }
}
