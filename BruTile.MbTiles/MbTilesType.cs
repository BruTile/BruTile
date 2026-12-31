// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

// This file was created by Felix Obermaier (www.ivv-aachen.de) 2011.

namespace BruTile.MbTiles;

/// <summary>
/// Tells if the tiles of an MBTiles file are a map of their own or have to be drawn on top of another map.
/// </summary>
public enum MbTilesType
{
    /// <summary>
    /// Not specified. As an argument of the constructor of <see cref="MbTilesTileSource"/> it means that the type is read
    /// from the file.
    /// </summary>
    None,

    /// <summary>
    /// A map of its own, to draw below other layers. This is also used when the file has no type.
    /// </summary>
    BaseLayer,

    /// <summary>
    /// Tiles to draw on top of another map.
    /// </summary>
    Overlay
}
