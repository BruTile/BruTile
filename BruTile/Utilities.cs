// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace BruTile;

/// <summary>
/// Helper methods that BruTile uses itself and that can be useful when you write a tile source or a tile schema.
/// </summary>
public static class Utilities
{
    /// <summary>
    /// Reads a stream from its current position to its end. The stream is not closed.
    /// </summary>
    /// <param name="stream">The stream to read from.</param>
    /// <returns>The data that was read. It is empty when the stream was already at its end.</returns>
    public static byte[] ReadFully(Stream stream)
    {
        //thanks to: http://www.yoda.arachsys.com/csharp/readbinary.html
        var buffer = new byte[32768];
        using var ms = new MemoryStream();
        while (true)
        {
            var read = stream.Read(buffer, 0, buffer.Length);
            if (read <= 0)
            {
                return ms.ToArray();
            }
            ms.Write(buffer, 0, read);
        }
    }

    /// <summary>
    /// Gets the zoom level that fits best to the resolution of a map view: the one of which
    /// <see cref="Resolution.UnitsPerPixel"/> has the smallest difference with <paramref name="unitsPerPixel"/>.
    /// </summary>
    /// <param name="resolutions">The zoom levels to choose from, normally <see cref="ITileSchema.Resolutions"/>.</param>
    /// <param name="unitsPerPixel">The resolution of the map view, in map units per pixel.</param>
    /// <returns>The zoom level, which is a key of <paramref name="resolutions"/>. When two levels are equally near it is the
    /// one with the highest units per pixel, which shows less detail.</returns>
    /// <exception cref="ArgumentException"><paramref name="resolutions"/> is empty.</exception>
    public static int GetNearestLevel(IDictionary<int, Resolution> resolutions, double unitsPerPixel)
    {
        if (resolutions.Count == 0)
        {
            throw new ArgumentException("No tile resolutions");
        }

        var orderedResolutions = resolutions.OrderByDescending(r => r.Value.UnitsPerPixel).ToList();

        //smaller than smallest
        if (orderedResolutions.Last().Value.UnitsPerPixel > unitsPerPixel) return orderedResolutions.Last().Key;

        //bigger than biggest
        if (orderedResolutions.First().Value.UnitsPerPixel < unitsPerPixel) return orderedResolutions.First().Key;

        var result = -1;
        var resultDistance = double.MaxValue;
        foreach (var current in orderedResolutions)
        {
            var distance = Math.Abs(current.Value.UnitsPerPixel - unitsPerPixel);
            if (distance < resultDistance)
            {
                result = current.Key;
                resultDistance = distance;
            }
        }
        if (result < 0) throw new Exception("Unexpected error when calculating nearest level");
        return result;
    }

    /// <summary>
    /// The version of the BruTile assembly, only the major and minor number, for example '6.1'.
    /// </summary>
    public static string Version
    {
        get
        {
            var assembly = typeof(Utilities).GetTypeInfo().Assembly;
            if (assembly.FullName is null)
                throw new Exception("Assembly.FullName is null");
            var assemblyName = new AssemblyName(assembly.FullName);
            if (assemblyName.Version is null)
                throw new Exception("AssemblyName.Version is null");
            return assemblyName.Version.Major + "." + assemblyName.Version.Minor;
        }
    }
}
