// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

// This file was created by Felix Obermaier (www.ivv-aachen.de) 2011.

namespace BruTile.MbTiles;

/// <summary>
/// The formats of the tiles in an MBTiles file that BruTile knows. The name of the format is in
/// <see cref="ITileSchema.Format"/> of the schema that <see cref="MbTilesTileSource"/> reads from the file.
/// </summary>
public enum MbTilesFormat
{
    /// <summary>
    /// PNG images. This is also used when the file has no format, or one that is not in this list.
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

    /// <summary>
    /// WebP images.
    /// </summary>
    Webp,

    /// <summary>
    /// Vector tiles in the protobuf format. These are not images: BruTile returns the data as it is, which is normally
    /// compressed with gzip, and does not decompress or draw it.
    /// </summary>
    Pbf
}
