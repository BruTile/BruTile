// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Osmdroid;

/// <summary>
/// The formats of the tiles in an Osmdroid archive that BruTile knows. The name of the format is in
/// <see cref="ITileSchema.Format"/> of the schema that <see cref="OsmdroidTilesTileSource"/> makes. It is recognized from the
/// content of the first tile.
/// </summary>
public enum OsmdroidTilesFormat
{
    /// <summary>
    /// PNG images. This is also used when the format is not recognized.
    /// </summary>
    Png,

    /// <summary>
    /// JPEG images.
    /// </summary>
    Jpg,

    /// <summary>
    /// JPEG images. The same value as <see cref="Jpg"/>.
    /// </summary>
    Jpeg = Jpg,
}