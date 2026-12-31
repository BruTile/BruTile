// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BruTile.Cache;
using BruTile.FileSystem;
using BruTile.Predefined;
using BruTile.Web;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of documentation/mkdocs/docs/caches.md.
/// </summary>
internal static class CacheSample
{
    public static async Task RunAsync()
    {
        // Start without the tiles of a previous run
        if (Directory.Exists("tile-cache"))
            Directory.Delete("tile-cache", true);

        // Answers the requests itself, so that this sample needs no network and does not use a tile service
        using var tileService = new FakeTileService();
        using var httpClient = new HttpClient(tileService);
        httpClient.DefaultRequestHeaders.Add("User-Agent", "User-Agent-For-BruTile-Concepts-Sample");

        // --8<-- [start:file-cache]
        // Tiles older than 7 days are requested again
        var fileCache = new FileCache("tile-cache/openstreetmap", "png", TimeSpan.FromDays(7));

        var tileSource = new HttpTileSource(new GlobalSphericalMercator(0, 18),
            "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
            name: "OSM",
            persistentCache: fileCache);
        // --8<-- [end:file-cache]

        // --8<-- [start:known-tile-source]
        var knownTileSource = KnownTileSources.Create(KnownTileSource.OpenStreetMap, persistentCache: fileCache);
        // --8<-- [end:known-tile-source]

        var tileInfo = tileSource.Schema.GetTileInfos(tileSource.Schema.Extent, 0).First();

        // The first call sends a request, the other two find the tile in the cache
        await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
        await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
        await knownTileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
        Console.WriteLine($"Tiles asked: 3, requests sent: {tileService.RequestCount}");

        // --8<-- [start:file-tile-source]
        var offlineTileSource = new FileTileSource(new GlobalSphericalMercator(0, 18), "tile-cache/openstreetmap", "png");
        var tile = await offlineTileSource.GetTileAsync(tileInfo); // Null when the folder does not have the tile
        // --8<-- [end:file-tile-source]
        Console.WriteLine($"Tile from the folder: {tile?.Length ?? 0} bytes");

        // --8<-- [start:memory-cache]
        // With more than 300 tiles, the tiles that were not used for the longest time are removed until 200 are left
        using var memoryCache = new MemoryCache<byte[]>(minTiles: 200, maxTiles: 300);

        var data = memoryCache.Find(tileInfo.Index);
        if (data is null)
        {
            data = await tileSource.GetTileAsync(httpClient, tileInfo, CancellationToken.None);
            if (data is not null)
                memoryCache.Add(tileInfo.Index, data);
        }
        // --8<-- [end:memory-cache]
        Console.WriteLine($"Tiles in memory: {memoryCache.TileCount}");
    }

    private sealed class FakeTileService : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) });
        }
    }
}
