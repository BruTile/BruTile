// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Wms;

/// <summary>
/// The exception for a WMS document in which a required part is missing.
/// </summary>
public class WmsParsingException : System.Exception
{
    /// <summary>
    /// Creates the exception with a general message.
    /// </summary>
    public WmsParsingException()
    { }

    /// <summary>
    /// Creates the exception with a message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public WmsParsingException(string message)
        : base(message)
    { }

    /// <summary>
    /// Creates the exception with a message and its cause.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="inner">The exception that caused this one.</param>
    public WmsParsingException(string message, System.Exception inner)
        : base(message, inner)
    { }

    /// <summary>
    /// Creates the exception for a missing attribute. It does not throw it.
    /// </summary>
    /// <param name="attribute">The name of the attribute.</param>
    /// <returns>The new exception.</returns>
    public static WmsParsingException AttributeNotFound(string attribute)
    {
        return new WmsParsingException($"'{attribute}' attribute not found");
    }

    /// <summary>
    /// Creates the exception for a missing element. It does not throw it.
    /// </summary>
    /// <param name="element">The name of the element.</param>
    /// <returns>The new exception.</returns>
    public static WmsParsingException ElementNotFound(string element)
    {
        return new WmsParsingException($"'<{element}>' element not found");
    }
}
