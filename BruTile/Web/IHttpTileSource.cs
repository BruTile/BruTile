// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace BruTile;

/// <summary>
/// A tile source that gets its tiles from the web, with an <see cref="HttpClient"/> that you pass to it. For tiles that
/// are stored on the device see <see cref="ILocalTileSource"/>.
/// </summary>
public interface IHttpTileSource : ITileSource
{
    /// <summary>
    /// Gets the data of a tile.
    /// </summary>
    /// <param name="httpClient">The client to send the request with. Use one client for all requests.</param>
    /// <param name="tileInfo">The tile to get. You normally get it from
    /// <see cref="ITileSchema.GetTileInfos(Extent, double)"/> of <see cref="ITileSource.Schema"/>.</param>
    /// <param name="cancellation">Cancels the request, for example when the tile is not in view anymore. Null means that the
    /// request can not be canceled.</param>
    /// <returns>The content of the tile as the service sends it, usually an encoded image such as a png or jpeg file, or null
    /// when there is no tile.</returns>
    Task<byte[]?> GetTileAsync(HttpClient httpClient, TileInfo tileInfo, CancellationToken? cancellation = null);
}
