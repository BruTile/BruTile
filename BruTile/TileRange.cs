// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile;

/// <summary>
/// A rectangular block of tiles of one zoom level. The zoom level itself is not part of it.
/// </summary>
public readonly struct TileRange
{
    /// <summary>
    /// The number of the first column, the one on the left.
    /// </summary>
    public int FirstCol { get; }
    /// <summary>
    /// The number of the first row, the one with the lowest number. This is the bottom row or the top row, depending on
    /// <see cref="ITileSchema.YAxis"/> of the schema.
    /// </summary>
    public int FirstRow { get; }
    /// <summary>
    /// The number of columns.
    /// </summary>
    public int ColCount { get; }
    /// <summary>
    /// The number of rows.
    /// </summary>
    public int RowCount { get; }
    /// <summary>
    /// The number of the last column. It is part of the range.
    /// </summary>
    public int LastCol => FirstCol + ColCount - 1;
    /// <summary>
    /// The number of the last row. It is part of the range.
    /// </summary>
    public int LastRow => FirstRow + RowCount - 1;

    /// <summary>
    /// Creates a range of one tile.
    /// </summary>
    /// <param name="col">The column of the tile.</param>
    /// <param name="row">The row of the tile.</param>
    public TileRange(int col, int row) : this(col, row, 1, 1)
    { }

    /// <summary>
    /// Creates a range of tiles.
    /// </summary>
    /// <param name="firstCol">The number of the first column.</param>
    /// <param name="firstRow">The number of the first row.</param>
    /// <param name="colCount">The number of columns, not the number of the last column.</param>
    /// <param name="rowCount">The number of rows, not the number of the last row.</param>
    public TileRange(int firstCol, int firstRow, int colCount, int rowCount) : this()
    {
        FirstCol = firstCol;
        FirstRow = firstRow;
        ColCount = colCount;
        RowCount = rowCount;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj is not TileRange range)
            return false;

        return Equals(range);
    }

    /// <summary>
    /// Tells if another range has the same columns and rows.
    /// </summary>
    /// <param name="tileRange">The range to compare with.</param>
    /// <returns>True if they are equal.</returns>
    public bool Equals(TileRange tileRange)
    {
        return
          FirstCol == tileRange.FirstCol &&
          ColCount == tileRange.ColCount &&
          FirstRow == tileRange.FirstRow &&
          RowCount == tileRange.RowCount;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return FirstCol ^ ColCount ^ FirstRow ^ RowCount;
    }

    /// <summary>
    /// Tells if two ranges have the same columns and rows.
    /// </summary>
    /// <param name="tileRange1">The first range.</param>
    /// <param name="tileRange2">The second range.</param>
    /// <returns>True if they are equal.</returns>
    public static bool operator ==(TileRange tileRange1, TileRange tileRange2)
    {
        return Equals(tileRange1, tileRange2);
    }

    /// <summary>
    /// Tells if two ranges differ in their columns or rows.
    /// </summary>
    /// <param name="tileRange1">The first range.</param>
    /// <param name="tileRange2">The second range.</param>
    /// <returns>True if they are not equal.</returns>
    public static bool operator !=(TileRange tileRange1, TileRange tileRange2)
    {
        return !Equals(tileRange1, tileRange2);
    }
}
