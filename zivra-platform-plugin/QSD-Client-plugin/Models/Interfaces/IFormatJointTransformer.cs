namespace QSD_Client_plugin.interfaces;

/// <summary>
///     Defines a method to transform a joint format.
/// </summary>
public interface IFormatJointTransformer<T>
{
    /// <summary>
    ///     Transforms the joint into the desired format.
    /// </summary>
    /// <returns>A string representing the transformed joint format.</returns>
    T Transform();
}