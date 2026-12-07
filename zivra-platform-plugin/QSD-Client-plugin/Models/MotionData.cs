namespace QSD_Client_plugin.Models;

/**
 * Represents all the offsets and channels of a given joint and each of its sub-joints
 */
public class MotionData
{
    /// <summary>
    ///     Contains the offset and channels of all joints seperated by spaces
    ///     Offset and channel come in pairs [(offset, channel)]
    /// </summary>
    public List<float> FrameData { get; } = new();

    /// <summary>
    ///     Store the motion data for each sub-joint in the given joint.
    /// </summary>
    /// <param name="joint"></param>
    public void AddFrame(Joint joint)
    {
        var offset = joint.Offset;
        var channels = joint.Channels;

        // Add position
        if (joint.IsRoot)
        {
            FrameData.Add(offset.X);
            FrameData.Add(offset.Y);
            FrameData.Add(offset.Z);
        }

        // Add rotation
        FrameData.Add(channels.Z);
        FrameData.Add(channels.X);
        FrameData.Add(channels.Y);


        foreach (var subJoint in joint.SubJoints) AddFrame(subJoint);
    }
}