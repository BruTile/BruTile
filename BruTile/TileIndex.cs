// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;

namespace BruTile;

/// <summary>
/// Identifies a tile within a tile schema by its column, row and zoom level.
/// </summary>
/// <remarks>
/// The index only has a meaning together with its schema. With the same numbers a schema with
/// <see cref="YAxis.TMS"/> means another tile than a schema with <see cref="YAxis.OSM"/>. BruTile does not convert
/// between them.
/// </remarks>
/// <param name="col">The column, called x in the URL of most tile services.</param>
/// <param name="row">The row, called y in the URL of most tile services.</param>
/// <param name="level">The zoom level, called z in the URL of most tile services.</param>
public readonly struct TileIndex(int col, int row, int level) : IComparable
{
    /// <summary>
    /// The column. The numbers increase to the right.
    /// </summary>
    public int Col { get; } = col;
    /// <summary>
    /// The row. The numbers increase upwards or downwards, depending on <see cref="ITileSchema.YAxis"/> of the schema.
    /// </summary>
    public int Row { get; } = row;
    /// <summary>
    /// The zoom level, a key of <see cref="ITileSchema.Resolutions"/> of the schema.
    /// </summary>
    public int Level { get; } = level;

    /// <inheritdoc />
    /// <exception cref="ArgumentException"><paramref name="obj"/> is null or is not a <see cref="TileIndex"/>.</exception>
    public int CompareTo(object? obj)
    {
        if (obj is not TileIndex index)
        {
            throw new ArgumentException("object of type TileIndex was expected");
        }
        return CompareTo(index);
    }

    /// <summary>
    /// Compares this index with another one: first the column, then the row, then the zoom level.
    /// </summary>
    /// <param name="index">The index to compare with.</param>
    /// <returns>-1 when this index comes before <paramref name="index"/>, 1 when it comes after it, 0 when they are
    /// equal.</returns>
    public int CompareTo(TileIndex index)
    {
        if (Col < index.Col) return -1;
        if (Col > index.Col) return 1;
        if (Row < index.Row) return -1;
        if (Row > index.Row) return 1;
        if (Level < index.Level) return -1;
        if (Level > index.Level) return 1;
        return 0;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj is not TileIndex index)
            return false;

        return Equals(index);
    }

    /// <summary>
    /// Tells if the column, row and zoom level are the same as those of another index.
    /// </summary>
    /// <param name="index">The index to compare with.</param>
    /// <returns>True if they are equal.</returns>
    public bool Equals(TileIndex index)
    {
        return Col == index.Col && Row == index.Row && Level == index.Level;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return Col ^ Row ^ Level;
    }

    /// <summary>
    /// Tells if two indexes have the same column, row and zoom level.
    /// </summary>
    /// <param name="key1">The first index.</param>
    /// <param name="key2">The second index.</param>
    /// <returns>True if they are equal.</returns>
    public static bool operator ==(TileIndex key1, TileIndex key2)
    {
        return Equals(key1, key2);
    }

    /// <summary>
    /// Tells if two indexes differ in column, row or zoom level.
    /// </summary>
    /// <param name="key1">The first index.</param>
    /// <param name="key2">The second index.</param>
    /// <returns>True if they are not equal.</returns>
    public static bool operator !=(TileIndex key1, TileIndex key2)
    {
        return !Equals(key1, key2);
    }

    /// <summary>
    /// Tells if the first index comes before the second one, in the order of <see cref="CompareTo(TileIndex)"/>.
    /// </summary>
    /// <param name="key1">The first index.</param>
    /// <param name="key2">The second index.</param>
    /// <returns>True if <paramref name="key1"/> comes before <paramref name="key2"/>.</returns>
    public static bool operator <(TileIndex key1, TileIndex key2)
    {
        return (key1.CompareTo(key2) < 0);
    }

    /// <summary>
    /// Tells if the first index comes after the second one, in the order of <see cref="CompareTo(TileIndex)"/>.
    /// </summary>
    /// <param name="key1">The first index.</param>
    /// <param name="key2">The second index.</param>
    /// <returns>True if <paramref name="key1"/> comes after <paramref name="key2"/>.</returns>
    public static bool operator >(TileIndex key1, TileIndex key2)
    {
        return (key1.CompareTo(key2) > 0);
    }
}
