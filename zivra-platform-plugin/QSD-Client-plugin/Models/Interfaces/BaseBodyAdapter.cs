namespace QSD_Client_plugin.Models.Interfaces;

public abstract class BaseBodyAdapter
{
    protected Joint? Root { get; set; } 

    /// <summary>
    ///     Dictionary to store all joints by their unique IDs, used BVH joint names as standard.
    /// </summary>
    public Dictionary<string, Joint> joints { get; set; } = new();
    /// <summary>
    ///     Retrieve the joint with the specified ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="KeyNotFoundException"></exception>
    public Joint GetJoint(string id)
    {
        return joints.TryGetValue(id, out var joint)
            ? joint
            : throw new KeyNotFoundException($"Joint with ID '{id}' not found.");
    }

}