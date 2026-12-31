// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Wms;

/// <summary>
/// The exception for a value that a property of a WMS object does not allow.
/// </summary>
public class WmsPropertyException : System.Exception
{
    /// <summary>
    /// Creates the exception with a general message.
    /// </summary>
    public WmsPropertyException()
    { }

    /// <summary>
    /// Creates the exception with a message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public WmsPropertyException(string message)
        : base(message)
    { }

    /// <summary>
    /// Creates the exception with a message and its cause.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="inner">The exception that caused this one.</param>
    public WmsPropertyException(string message, System.Exception inner)
        : base(message, inner)
    { }

    /// <summary>
    /// Creates the exception for a value that has to be 1 or more. It does not throw it.
    /// </summary>
    /// <param name="property">The name of the property.</param>
    /// <param name="value">The value that is not allowed.</param>
    /// <returns>The new exception.</returns>
    public static WmsPropertyException PositiveInteger(string property, int value)
    {
        return new WmsPropertyException($"{property} requires a positive integer value. You tried to assign {value}");
    }

    /// <summary>
    /// Creates the exception for a value that has to be 0 or more. It does not throw it.
    /// </summary>
    /// <param name="property">The name of the property.</param>
    /// <param name="value">The value that is not allowed.</param>
    /// <returns>The new exception, which is a <see cref="WmsPropertyException"/>.</returns>
    public static System.Exception NonNegativeInteger(string property, int value)
    {
        return new WmsPropertyException(
            $"{property} requires a non-negative integer value. You tried to assign {value}");
    }
}
