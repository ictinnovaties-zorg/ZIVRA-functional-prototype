using QSD_Client_plugin.Enums;

namespace QSD_Client_plugin.Models;

/// <summary>
///     Represents a joint in the human body used to track the position and rotation using OpenXR format.
/// </summary>
public class Joint
{
    public string Name { get; set; }
    public List<Joint> SubJoints { get; }
    public Vector Offset { get; set; }
    public Quaternion Channels { get; set; }
    public bool IsRoot { get; set; } = false;
    public Joint(string name, Vector offset, Quaternion channels)
    {
        Name = name;
        Offset = offset;
        Channels = channels;
        SubJoints = new List<Joint>();
    }
    
    // Methode om een sub-joint toe te voegen aan deze joint
    public void AddSubJoint(Joint subJoint)
    {
        SubJoints.Add(subJoint);
    }

   
}