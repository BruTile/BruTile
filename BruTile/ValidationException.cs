// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile;

/// <summary>
/// Is thrown by <see cref="TileSchema.Validate"/> when a tile schema is not filled in completely.
/// </summary>
public class ValidationException : Exception
{
    // Todo: Replace with some standard exception
    /// <summary>
    /// Creates the exception with the default message of .NET.
    /// </summary>
    public ValidationException()
    { }
    /// <summary>
    /// Creates the exception with a message.
    /// </summary>
    /// <param name="message">Tells what is not filled in.</param>
    public ValidationException(string message) : base(message)
    { }
    /// <summary>
    /// Creates the exception with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">Tells what is not filled in.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ValidationException(string message, Exception innerException) : base(message, innerException)
    { }
}
