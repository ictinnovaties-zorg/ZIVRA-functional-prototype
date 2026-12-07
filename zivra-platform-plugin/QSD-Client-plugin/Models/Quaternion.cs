using System.Globalization;

namespace QSD_Client_plugin.Models;

/// <summary>
///     Represents a quaternion with X, Y, Z coordinates and an optional W component.
/// </summary>
public class Quaternion
{
    /// <summary>
    ///     Gets the X coordinate of the quaternion.
    /// </summary>
    public float X { get; }

    /// <summary>
    ///     Gets the Y coordinate of the quaternion.
    /// </summary>
    public float Y { get; }

    /// <summary>
    ///     Gets the Z coordinate of the quaternion.
    /// </summary>
    public float Z { get; }

    /// <summary>
    ///     Gets the optional W component of the quaternion.
    /// </summary>
    public float? W { get; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Quaternion" /> class with the specified coordinates.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    /// <param name="z">The Z coordinate.</param>
    /// <param name="w">The optional W component. Default is null.</param>
    public Quaternion(float x, float y, float z, float? w = null)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    /// <summary>
    ///     Returns a string that represents the current quaternion.
    /// </summary>
    /// <returns>A string that represents the current quaternion in the format "X Y Z W" with four decimal places.</returns>
    public override string ToString()
    {
        return $"{X.ToString("F2", CultureInfo.InvariantCulture)} {Y.ToString("F2", CultureInfo.InvariantCulture)} {Z.ToString("F2", CultureInfo.InvariantCulture)} {(W?.ToString("F2", CultureInfo.InvariantCulture) ?? "")}";
    }
}