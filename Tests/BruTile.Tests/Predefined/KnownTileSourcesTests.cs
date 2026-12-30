// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using BruTile.Cache;
using BruTile.Predefined;
using NUnit.Framework;
using Assert = NUnit.Framework.Legacy.ClassicAssert;

namespace BruTile.Tests.Predefined;

[TestFixture]
public class KnownTileSourcesTests
{
    [TestCase(KnownTileSource.BingAerial)]
    [TestCase(KnownTileSource.BingHybrid)]
    [TestCase(KnownTileSource.BingRoads)]
#pragma warning disable CS0618 // The staging sources are obsolete, but have to keep working like before
    [TestCase(KnownTileSource.BingAerialStaging)]
    [TestCase(KnownTileSource.BingHybridStaging)]
    [TestCase(KnownTileSource.BingRoadsStaging)]
#pragma warning restore CS0618
    public void CreateShouldPreservePersistentCacheForBingSources(KnownTileSource source)
    {
        // Arrange
        var persistentCache = new TestPersistentCache();

        // Act
        var tileSource = KnownTileSources.Create(source, persistentCache: persistentCache);

        // Assert
        Assert.AreSame(persistentCache, tileSource.PersistentCache);
    }

    [TestCase(KnownTileSource.OpenCycleMap, "https://tile.thunderforest.com/cycle/7/3/5.png?apikey=my-key")]
    [TestCase(KnownTileSource.OpenCycleMapTransport, "https://tile.thunderforest.com/transport/7/3/5.png?apikey=my-key")]
    public void CreateShouldPutTheApiKeyInTheUrlOfThunderforestSources(KnownTileSource source, string expectedUrl)
    {
        // Arrange
        var tileSource = KnownTileSources.Create(source, apiKey: "my-key");

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual(expectedUrl, url.ToString());
    }

    [TestCase(KnownTileSource.OpenCycleMap, "https://tile.thunderforest.com/cycle/7/3/5.png")]
    [TestCase(KnownTileSource.OpenCycleMapTransport, "https://tile.thunderforest.com/transport/7/3/5.png")]
    public void CreateShouldLeaveTheApiKeyOutOfTheUrlOfThunderforestSourcesWhenThereIsNone(KnownTileSource source, string expectedUrl)
    {
        // Arrange
        var tileSource = KnownTileSources.Create(source);

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual(expectedUrl, url.ToString());
    }

    [TestCase(KnownTileSource.StamenToner, "https://tiles.stadiamaps.com/tiles/stamen_toner/7/3/5.png?api_key=my-key")]
    [TestCase(KnownTileSource.StamenTonerLite, "https://tiles.stadiamaps.com/tiles/stamen_toner_lite/7/3/5.png?api_key=my-key")]
    [TestCase(KnownTileSource.StamenWatercolor, "https://tiles.stadiamaps.com/tiles/stamen_watercolor/7/3/5.jpg?api_key=my-key")]
    [TestCase(KnownTileSource.StamenTerrain, "https://tiles.stadiamaps.com/tiles/stamen_terrain/7/3/5.png?api_key=my-key")]
    public void CreateShouldPutTheApiKeyInTheUrlOfStamenSources(KnownTileSource source, string expectedUrl)
    {
        // Arrange
        var tileSource = KnownTileSources.Create(source, apiKey: "my-key");

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual(expectedUrl, url.ToString());
    }

    [Test]
    public void CreateShouldLeaveTheApiKeyOutOfTheUrlOfStamenSourcesWhenThereIsNone()
    {
        // Arrange
        var tileSource = KnownTileSources.Create(KnownTileSource.StamenToner);

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual("https://tiles.stadiamaps.com/tiles/stamen_toner/7/3/5.png", url.ToString());
    }

    [TestCase(KnownTileSource.HereNormal, "https://maps.hereapi.com/v3/base/mc/7/3/5/png8?style=explore.day&size=256&apiKey=my-key")]
    [TestCase(KnownTileSource.HereSatellite, "https://maps.hereapi.com/v3/base/mc/7/3/5/jpeg?style=satellite.day&size=256&apiKey=my-key")]
    [TestCase(KnownTileSource.HereHybrid, "https://maps.hereapi.com/v3/base/mc/7/3/5/jpeg?style=explore.satellite.day&size=256&apiKey=my-key")]
    [TestCase(KnownTileSource.HereTerrain, "https://maps.hereapi.com/v3/base/mc/7/3/5/png8?style=topo.day&size=256&apiKey=my-key")]
    public void CreateShouldPutTheApiKeyInTheUrlOfHereSources(KnownTileSource source, string expectedUrl)
    {
        // Arrange
        var tileSource = KnownTileSources.Create(source, apiKey: "my-key");

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual(expectedUrl, url.ToString());
    }

    [Test]
    public void CreateShouldLeaveTheApiKeyOutOfTheUrlOfHereSourcesWhenThereIsNone()
    {
        // Arrange
        var tileSource = KnownTileSources.Create(KnownTileSource.HereNormal);

        // Act
        var url = tileSource.GetUrl(new TileInfo { Index = new TileIndex(3, 5, 7) });

        // Assert
        Assert.AreEqual("https://maps.hereapi.com/v3/base/mc/7/3/5/png8?style=explore.day&size=256", url.ToString());
    }

    [TestCase(KnownTileSource.OpenStreetMap, false)]
    [TestCase(KnownTileSource.OpenCycleMap, true)]
    [TestCase(KnownTileSource.OpenCycleMapTransport, true)]
    [TestCase(KnownTileSource.BingAerial, false)]
    [TestCase(KnownTileSource.StamenToner, true)]
    [TestCase(KnownTileSource.StamenTonerLite, true)]
    [TestCase(KnownTileSource.StamenWatercolor, true)]
    [TestCase(KnownTileSource.StamenTerrain, true)]
    [TestCase(KnownTileSource.EsriWorldTopo, false)]
    [TestCase(KnownTileSource.BKGTopPlusColor, false)]
    [TestCase(KnownTileSource.HereNormal, true)]
    public void RequiresApiKeyShouldTellWhichSourcesNeedAKey(KnownTileSource source, bool expected)
    {
        // Act
        var requiresApiKey = KnownTileSources.RequiresApiKey(source);

        // Assert
        Assert.AreEqual(expected, requiresApiKey);
    }

    private class TestPersistentCache : IPersistentCache<byte[]>
    {
        public void Add(TileIndex index, byte[] tile)
        {
        }

        public void Remove(TileIndex index)
        {
        }

        public byte[]? Find(TileIndex index)
        {
            return null;
        }
    }
}
