using QSD_Client_plugin.Enums;

namespace QSD_Client_plugin.Models.Adapters.Hands;

public class XrBodyHandsAdapter : AbstractHandAdapter
{
    // Create the root wrist joint and all its child joints (fingers)
    protected override Joint CreateRoot(HandTypes side)
    {
        // Create the wrist joint
        var wrist = new Joint(side + "_Wrist", new Vector(0, 0, 0), new Quaternion(0, 0, 0));

        // Add all fingers to the wrist joint
        wrist.AddSubJoint(CreateFinger(
            new Dictionary<BvhNames, Vector>
            {
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Thumb_Base"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Thumb_MCP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Thumb_IP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Thumb_Tip"), new Vector(0.1f, 0, 0) }
            },
            new[] { "ThumbMetacarpal", "ThumbProximal", "ThumbDistal", "ThumbTip" }
        ));

        wrist.AddSubJoint(CreateFinger(
            new Dictionary<BvhNames, Vector>
            {
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Index_Base"), new Vector(0.2f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Index_MCP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Index_PIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Index_DIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Index_Tip"), new Vector(0.1f, 0, 0) }
            },
            new[] { "IndexMetacarpal", "IndexProximal", "IndexIntermediate", "IndexDistal", "IndexTip" }
        ));

        wrist.AddSubJoint(CreateFinger(
            new Dictionary<BvhNames, Vector>
            {
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Middle_Base"), new Vector(0.3f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Middle_MCP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Middle_PIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Middle_DIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Middle_Tip"), new Vector(0.1f, 0, 0) }
            },
            new[] { "MiddleMetacarpal", "MiddleProximal", "MiddleIntermediate", "MiddleDistal", "MiddleTip" }
        ));

        wrist.AddSubJoint(CreateFinger(
            new Dictionary<BvhNames, Vector>
            {
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Ring_Base"), new Vector(0.4f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Ring_MCP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Ring_PIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Ring_DIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Ring_Tip"), new Vector(0.1f, 0, 0) }
            },
            new[] { "RingMetacarpal", "RingProximal", "RingIntermediate", "RingDistal", "RingTip" }
        ));

        wrist.AddSubJoint(CreateFinger(
            new Dictionary<BvhNames, Vector>
            {
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Pinky_Base"), new Vector(0.5f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Pinky_MCP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Pinky_PIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Pinky_DIP"), new Vector(0.1f, 0, 0) },
                { (BvhNames)Enum.Parse(typeof(BvhNames), side + "_Pinky_Tip"), new Vector(0.1f, 0, 0) }
            },
            new[] { "LittleMetacarpal", "LittleProximal", "LittleIntermediate", "LittleDistal", "LittleTip" }
        ));


        joints.Add("Wrist", wrist);
        return wrist;
    }

    // Helper method to create a finger with its joints
    private Joint CreateFinger(Dictionary<BvhNames, Vector> jointPositions, string[] ids)
    {
        if (jointPositions.Count != ids.Length)
            throw new ArgumentException("Mismatch between joint positions and IDs.");

        Joint? fingerRoot = null;
        Joint? lastJoint = null;

        var i = 0;
        foreach (var joint in jointPositions)
        {
            var currentJoint = new Joint(joint.Key.ToString(), joint.Value, new Quaternion(0, 0, 0));

            // Add the current joint to the global joints dictionary
            joints.Add(ids[i], currentJoint);

            // Link the joints together
            if (fingerRoot == null)
                fingerRoot = currentJoint;
            else
                lastJoint?.AddSubJoint(currentJoint);

            lastJoint = currentJoint;
            i++;
        }

        return fingerRoot ?? throw new ArgumentNullException("Finger root joint creation failed.");
    }
}
