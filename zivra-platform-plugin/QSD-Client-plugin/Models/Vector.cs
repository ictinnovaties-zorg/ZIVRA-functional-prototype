using System.Globalization;

namespace QSD_Client_plugin.Models;

/// <summary>
///     Represents a 3D vector with X, Y, and Z coordinates.
/// </summary>
public class Vector
{
    /// <summary>
    ///     Gets the X coordinate of the vector.
    /// </summary>
    public float X { get; }

    /// <summary>
    ///     Gets the Y coordinate of the vector.
    /// </summary>
    public float Y { get; }

    /// <summary>
    ///     Gets the Z coordinate of the vector.
    /// </summary>
    public float Z { get; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="QSD_Client_plugin.Models.Vector" /> class with the specified
    ///     coordinates.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    /// <param name="z">The Z coordinate.</param>
    public Vector(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    ///     Returns a string that represents the current vector.
    /// </summary>
    /// <returns>A string that represents the current vector in the format "X Y Z" with four decimal places.</returns>
    public override string ToString()
    {
        return $"{X.ToString("F2", CultureInfo.InvariantCulture)} {Y.ToString("F2", CultureInfo.InvariantCulture)} {Z.ToString("F2", CultureInfo.InvariantCulture)}";
    }
}