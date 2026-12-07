using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Motion;

namespace ZivraPlatformAPI.Utils
{
    public static class MotionUtils
    {
        /// <summary>
        /// Updates the indexes of the bones
        /// </summary>
        /// <param name="configs"></param>
        /// <param name="header"></param>
        /// <param name="frame">Used to check if index is bigger then array</param>
        /// <returns>List with MotionAnalysisConfig with the updated indexes</returns>
        public static List<MotionAnalysisConfig> SetBoneIndexMotionAnalysisConfig(List<MotionAnalysisConfig> configs, BvhFileHeader header, List<float> frame)
        {
            if (configs.Count != 0)
            {
                foreach (MotionAnalysisConfig config in configs)
                {
                    foreach (var bone in config.Bones)
                    {
                        int bvhFileIndex = getBoneFrameIndex(bone.RotationAxis, bone.BvhBoneName, header);
                        if (bvhFileIndex < 0)
                        {
                            throw new ArgumentException($"Bone {bone.BvhBoneName} not found in the BVH file.");
                        }
                        if (bvhFileIndex >= frame.Count)
                        {
                            throw new ArgumentOutOfRangeException($"Frame does not contain enough data for bone {bone.BvhBoneName}.");
                        }
                        bone.BvhFileIndex = bvhFileIndex;
                    }
                }
            }
            return configs;
        }

        /// <summary>
        /// Gets the index of the specified bone's rotation axis in the BVH file.
        /// </summary>
        /// <param name="axis">can be x, y or z</param>
        /// <param name="boneName">Name of the bone: "L_Wrist"</param>
        /// <param name="bvhFileHeader">Header of the bvhfile</param>
        /// <returns>index of the bone's rotation</returns>
        private static int getBoneFrameIndex(char axis, string boneName, BvhFileHeader bvhFileHeader)
        {
            var lines = bvhFileHeader.Data.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            int currentIndex = 0;
            bool boneFound = false;

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();

                // Check if the line defines the target bone
                if (trimmedLine.StartsWith("JOINT") || trimmedLine.StartsWith("ROOT"))
                {
                    if (trimmedLine.Contains(boneName))
                    {
                        boneFound = true;
                    }
                }

                // If the bone is found, look for its CHANNELS
                if (boneFound && trimmedLine.StartsWith("CHANNELS"))
                {
                    var channels = trimmedLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToList(); // Skip "CHANNELS" keyword
                    int positionChannelCount = 0;

                    for (int i = 0; i < channels.Count; i++)
                    {
                        if (channels[i].EndsWith("position", StringComparison.InvariantCultureIgnoreCase))
                        {
                            positionChannelCount++;
                        }
                        else if (channels[i].StartsWith(axis.ToString(), StringComparison.InvariantCultureIgnoreCase) &&
                                 channels[i].EndsWith("rotation", StringComparison.InvariantCultureIgnoreCase))
                        {
                            return currentIndex + i - 1 ; // Return the index of the rotation axis starting at zero
                        }
                    }

                    currentIndex += channels.Count;
                }

                // If the line defines CHANNELS, increment the current index
                if (trimmedLine.StartsWith("CHANNELS"))
                {
                    var channelCount = int.Parse(trimmedLine.Split(' ')[1]); // First number after "CHANNELS"
                    currentIndex += channelCount;
                }
            }

            throw new Exception($"Bone '{boneName}' with axis '{axis}' not found in the BVH hierarchy.");
        }
    }
}
