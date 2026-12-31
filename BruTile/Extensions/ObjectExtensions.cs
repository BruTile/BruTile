// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile.Extensions;

/// <summary>
/// Extension methods for all objects.
/// </summary>
public static class ObjectExtensions
{
    /// <summary>
    /// Disposes the object when it implements <see cref="IDisposable"/>. Otherwise it does nothing.
    /// </summary>
    /// <param name="obj">The object to dispose.</param>
    public static void DisposeIfDisposable(this object obj)
    {
        if (obj is IDisposable disposable)
            disposable.Dispose();
    }
}
