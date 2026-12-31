// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Globalization;

namespace BruTile;

/// <summary>
/// A rectangular area on the map. The coordinates are in map units, the units of the coordinate system in use, for
/// example meters for EPSG:3857. The extent itself does not know which coordinate system that is.
/// </summary>
public readonly struct Extent
{
    /// <summary>
    /// The X coordinate of the left side.
    /// </summary>
    public double MinX { get; }
    /// <summary>
    /// The Y coordinate of the bottom.
    /// </summary>
    public double MinY { get; }
    /// <summary>
    /// The X coordinate of the right side.
    /// </summary>
    public double MaxX { get; }
    /// <summary>
    /// The Y coordinate of the top.
    /// </summary>
    public double MaxY { get; }

    /// <summary>
    /// The X coordinate of the center.
    /// </summary>
    public double CenterX => (MinX + MaxX) / 2.0;
    /// <summary>
    /// The Y coordinate of the center.
    /// </summary>
    public double CenterY => (MinY + MaxY) / 2.0;
    /// <summary>
    /// The width in map units.
    /// </summary>
    public double Width => MaxX - MinX;
    /// <summary>
    /// The height in map units.
    /// </summary>
    public double Height => MaxY - MinY;
    /// <summary>
    /// The width multiplied by the height, in square map units.
    /// </summary>
    public double Area => Width * Height;

    /// <summary>
    /// Gets the area that this extent and another one have in common. Check with <see cref="Intersects"/> first if there is
    /// such an area.
    /// </summary>
    /// <param name="other">The other extent.</param>
    /// <returns>The common area. Its width or height is 0 when the extents only touch each other.</returns>
    /// <exception cref="ArgumentException">The extents have nothing in common.</exception>
    public Extent Intersect(Extent other)
    {
        return new Extent(
            Math.Max(MinX, other.MinX),
            Math.Max(MinY, other.MinY),
            Math.Min(MaxX, other.MaxX),
            Math.Min(MaxY, other.MaxY));
    }

    /// <summary>
    /// Creates an extent. Note the order: first both minimum values, then both maximum values.
    /// </summary>
    /// <param name="minX">The X coordinate of the left side.</param>
    /// <param name="minY">The Y coordinate of the bottom.</param>
    /// <param name="maxX">The X coordinate of the right side.</param>
    /// <param name="maxY">The Y coordinate of the top.</param>
    /// <exception cref="ArgumentException"><paramref name="minX"/> is larger than <paramref name="maxX"/>, or
    /// <paramref name="minY"/> is larger than <paramref name="maxY"/>.</exception>
    public Extent(double minX, double minY, double maxX, double maxY) : this()
    {
        MinX = minX;
        MinY = minY;
        MaxX = maxX;
        MaxY = maxY;

        if (minX > maxX || minY > maxY)
        {
            throw new ArgumentException("min should be smaller than max");
        }
    }

    /// <summary>
    /// Tells if this extent and another one overlap or touch each other.
    /// </summary>
    /// <param name="box">The other extent.</param>
    /// <returns>True if they overlap, and also if they only share a side or a corner.</returns>
    public bool Intersects(Extent box)
    {
        return !(
                    box.MinX > MaxX ||
                    box.MaxX < MinX ||
                    box.MinY > MaxY ||
                    box.MaxY < MinY);
    }

    /// <summary>
    /// Gets the extent as text: 'MinX,MinY,MaxX,MaxY', with a point as the decimal separator.
    /// </summary>
    /// <returns>The extent as text.</returns>
    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture,
                             "{0},{1},{2},{3}", MinX, MinY, MaxX, MaxY);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj is not Extent extent)
        {
            return false;
        }
        return Equals(extent);
    }

    /// <summary>
    /// Tells if another extent has the same coordinates. There is no tolerance for rounding differences.
    /// </summary>
    /// <param name="extent">The extent to compare with.</param>
    /// <returns>True if they are equal.</returns>
    public bool Equals(Extent extent)
    {
        if (Math.Abs(MinX - extent.MinX) > double.Epsilon)
        {
            return false;
        }

        if (Math.Abs(MinY - extent.MinY) > double.Epsilon)
        {
            return false;
        }

        if (Math.Abs(MaxX - extent.MaxX) > double.Epsilon)
        {
            return false;
        }

        if (Math.Abs(MaxY - extent.MaxY) > double.Epsilon)
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return MinX.GetHashCode() ^ MinY.GetHashCode() ^ MaxX.GetHashCode() ^ MaxY.GetHashCode();
    }

    /// <summary>
    /// Tells if two extents have the same coordinates. There is no tolerance for rounding differences.
    /// </summary>
    /// <param name="extent1">The first extent.</param>
    /// <param name="extent2">The second extent.</param>
    /// <returns>True if they are equal.</returns>
    public static bool operator ==(Extent extent1, Extent extent2)
    {
        return extent1.Equals(extent2);
    }

    /// <summary>
    /// Tells if two extents have different coordinates. There is no tolerance for rounding differences.
    /// </summary>
    /// <param name="extent1">The first extent.</param>
    /// <param name="extent2">The second extent.</param>
    /// <returns>True if they are not equal.</returns>
    public static bool operator !=(Extent extent1, Extent extent2)
    {
        return !extent1.Equals(extent2);
    }
}
