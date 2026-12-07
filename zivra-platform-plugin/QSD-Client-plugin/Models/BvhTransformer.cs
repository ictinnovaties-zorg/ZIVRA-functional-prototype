using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using QSD_Client_plugin.interfaces;
using QSD_Client_plugin.Models;

namespace QSD_Client_plugin.models;

public class BvhTransformer 
{
    private readonly Queue<float[]> _capturedFrames = new(); // To store frames
    private float _frameTimer = 0f; 
    private Joint RootJoint { get; }
    private float FrameTime => 0.0333f; // Default 30 FPS

    /// <param name="rootJoint">Used as a point to retrieve all connecting joints</param>
    public BvhTransformer(Joint rootJoint)
    {
        RootJoint = rootJoint;

    }

    public BvhTransformer()
    {
        
    }

    /// <summary>
    ///     Transforms the captured hierarchy and motion data into a BVH formatted string.
    /// </summary>
    /// <returns>A string containing the BVH representation of the hierarchy and motion data.</returns>
/*    public string Transform()
    {
        var bvhString = new StringBuilder();

        bvhString.Append(TransformHierarchy());
        bvhString.Append("\n");
        bvhString.Append("Frames: " + _capturedFrames.Count);
        bvhString.Append("\n");

        bvhString.Append("Frame Time: " + FrameTime.ToString("F2", CultureInfo.InvariantCulture));
        bvhString.Append("\n");

        foreach (var frame in _capturedFrames)
        {
            bvhString.AppendLine(string.Join(" ", frame.FrameData.Select(f => f.ToString("F6", CultureInfo.InvariantCulture))));
        }
        return bvhString.ToString();
    }*/

    /// <summary>
    ///     Transforms the hierarchy data into a BVH formatted string.
    /// </summary>
    /// <returns>A string containing the BVH hierarchy definition.</returns>
    public string TransformHierarchy()
    {
        var bvhString = new StringBuilder();

        bvhString.Append("HIERARCHY\n");
        bvhString.Append("ROOT " + RootJoint.Name + "\n");
        bvhString.Append("{\n");
        bvhString.Append("\tOFFSET 0.00 0.00 0.00\n");
        bvhString.Append("\tCHANNELS 6 Xposition Yposition Zposition Zrotation Xrotation Yrotation\n");

        if (RootJoint.SubJoints.Any())
        {
            foreach (var child in RootJoint.SubJoints)
            {
                bvhString.Append(GenerateJoint(1, child));
            }
        }
        else
        {
            bvhString.Append("\tEnd Site\n\t{\n\t\tOFFSET 1.0 0.0 0.0\n\t}\n");
        }

        bvhString.Append("}\n");
        bvhString.Append("MOTION\n");

        return bvhString.ToString();
    }

    private string GenerateJoint(int indentLevel, Joint joint)
    {
        var indent = new string('\t', indentLevel);
        var bvhString = new StringBuilder();

        bvhString.Append(indent + "JOINT " + joint.Name + "\n");
        bvhString.Append(indent + "{\n");
        bvhString.Append(indent + "\tOFFSET " + joint.Offset.X.ToString("F6", CultureInfo.InvariantCulture) + " " +
                         joint.Offset.Y.ToString("F6", CultureInfo.InvariantCulture) + " " +
                         joint.Offset.Z.ToString("F6", CultureInfo.InvariantCulture) + "\n");
        bvhString.Append(indent + "\tCHANNELS 3 Zrotation Xrotation Yrotation\n");

        if (joint.SubJoints.Any())
        {
            foreach (var child in joint.SubJoints)
            {
                bvhString.Append(GenerateJoint(indentLevel + 1, child));
            }
        }
        else
        {
            bvhString.Append(indent + "\tEnd Site\n");
            bvhString.Append(indent + "\t{\n");
            bvhString.Append(indent + "\t\tOFFSET 0.00 0.00 0.00\n");
            bvhString.Append(indent + "\t}\n");
        }

        bvhString.Append(indent + "}\n");

        return bvhString.ToString();
    }

    /// <summary>
    ///     Transforms the motion data into a JSON object structure.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns>An object containing the motion data in JSON-compatible structure.</returns>
    public object TransformMotiondata(Guid? guid)
    {
        var motionDataJson = new
        {
            Id = guid,
            Frames = _capturedFrames.Dequeue(),
        };

        return motionDataJson;
    }

    /// <summary>
    ///     Serializes the motion data object into a formatted JSON string.
    /// </summary>
    /// <param name="MotionData"></param>
    /// <returns>A string containing the JSON representation of the motion data.</returns>
    public string MotionDataToString(object MotionData)
    {
        var jsonString = JsonConvert.SerializeObject(MotionData, Formatting.Indented);

        return jsonString;
    }


    /// <summary>
    ///     Call upon when an event occurs on the client-side, this will save the current position and rotations of each joint.
    ///     WARNING! Position and rotation of the joints itself to be updated manually.
    /// </summary>
/*    public void Update()
    {
        _capturedFrames.Enqueue(CreateFrameData());
    }*/
    public void Update(string frame)
    {
        float[] frameData = frame.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(f => float.Parse(f, CultureInfo.InvariantCulture))
                             .ToArray();

        _capturedFrames.Enqueue(frameData);
    }

/*    private float[] CreateFrameData()
    {
        var frameData = new MotionData();
        frameData.AddFrame(RootJoint);
        return frameData;
    }*/

/*    public Queue<MotionData> GetMotionData()
    {
        return _capturedFrames;
    }
*/
    /// <summary>
    ///     Build entire BHV structure with all the Joint and each sub joints up-to BHV standard.
    /// </summary>
    /// <param name="joint"></param>
    /// <param name="bvhString"></param>
    /// <param name="indentLevel"></param>
    private void BuildHierarchy(Joint joint, StringBuilder bvhString, int indentLevel)
    {
        var indent = new string(' ', indentLevel * 2);
        var jointType = indentLevel == 0 ? "ROOT" : "JOINT";
        bvhString.Append(indent + jointType + " " + joint.Name);
        bvhString.Append("\n");

        bvhString.Append(indent + "{");
        bvhString.Append("\n");

        bvhString.Append(indent + "  OFFSET " + joint.Offset.X.ToString("F2", CultureInfo.InvariantCulture) + " " + joint.Offset.Y.ToString("F6", CultureInfo.InvariantCulture) +
                         " " + joint.Offset.Z.ToString("F2", CultureInfo.InvariantCulture));
        bvhString.Append("\n");

        bvhString.Append(indent + "  CHANNELS " + joint.Channels.Z.ToString("F2", CultureInfo.InvariantCulture) + " " +
                         joint.Channels.X.ToString("F2", CultureInfo.InvariantCulture) + " " + joint.Channels.Y.ToString("F6", CultureInfo.InvariantCulture) + " " +
                         joint.Channels.W?.ToString("F2", CultureInfo.InvariantCulture));
        bvhString.Append("\n");


        foreach (var subJoint in joint.SubJoints) BuildHierarchy(subJoint, bvhString, indentLevel + 1);

        bvhString.Append(indent + "}");
        bvhString.Append("\n");
    }

    public bool IsReadyToExport(int minimumFrameCount = 1)
    {
        return _capturedFrames.Count >= minimumFrameCount;
    }
}