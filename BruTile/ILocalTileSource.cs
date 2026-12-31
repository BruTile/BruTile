// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Threading.Tasks;

namespace BruTile;

/// <summary>
/// A tile source that reads its tiles from the device, for example from an MBTiles file or a folder. It needs no
/// <see cref="System.Net.Http.HttpClient"/>. For tiles from the web see <see cref="IHttpTileSource"/>.
/// </summary>
public interface ILocalTileSource : ITileSource
{
    /// <summary>
    /// Gets the data of a tile.
    /// </summary>
    /// <param name="tileInfo">The tile to get. You normally get it from
    /// <see cref="ITileSchema.GetTileInfos(Extent, double)"/> of <see cref="ITileSource.Schema"/>.</param>
    /// <returns>The content of the tile as it is stored, usually an encoded image such as a png or jpeg file, or null when
    /// the source does not have the tile.</returns>
    Task<byte[]?> GetTileAsync(TileInfo tileInfo);
}
