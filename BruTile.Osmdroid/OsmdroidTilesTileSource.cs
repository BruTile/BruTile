using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BruTile.Predefined;
using SQLite;

namespace BruTile.Osmdroid;

/// <summary>
/// A tile source that reads tiles from an Osmdroid archive, a sqlite database with tiles, for maps that work without a
/// connection.
/// </summary>
/// <remarks>
/// This class numbers the rows upwards (<see cref="YAxis.TMS"/>), although the archive itself numbers them downwards. When you
/// get the tiles from <see cref="Schema"/> this goes well by itself. When you create a <see cref="TileIndex"/> yourself, the
/// row has to be counted from the bottom.
/// </remarks>
public class OsmdroidTilesTileSource : ILocalTileSource
{
    private readonly SQLiteConnectionString _connectionString;

    /// <inheritdoc />
    public ITileSchema Schema { get; }
    /// <summary>
    /// Always 'Osmdroid', because the archive has no name.
    /// </summary>
    public string Name { get; }
    /// <summary>
    /// The attribution. The archive does not have one, so the text is 'Source: ' with the name of the tile provider in the
    /// archive. Set the attribution that the provider asks for.
    /// </summary>
    public Attribution Attribution { get; set; }

    private readonly Dictionary<int, TileRange>? _tileRange;

    /// <summary>
    /// Opens an Osmdroid archive.
    /// </summary>
    /// <param name="connectionString">The connection string of the archive, for example
    /// <c>new SQLiteConnectionString("tiles.sqlite", false)</c>.</param>
    /// <param name="schema">The tile schema of the archive. Null, the default, gives a <see cref="GlobalSphericalMercator"/> for
    /// the whole world. Its <see cref="ITileSchema.YAxis"/> has to be <see cref="YAxis.TMS"/>.</param>
    /// <param name="zoomLevels">The zoom levels in the archive. Pass them. When it is null, all levels from the lowest
    /// to the highest in the archive are used and all keys are read, which can take long. <see cref="GetTileAsync"/>
    /// then also returns null for tiles that are in the archive: for all tiles from zoom level 14, and for tiles of
    /// lower levels unless the rows in the archive are the same above and below the equator. When you pass a
    /// <paramref name="schema"/> it only matters if this is null or not. The values are not used.</param>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    public OsmdroidTilesTileSource(SQLiteConnectionString connectionString, ITileSchema? schema = null, IEnumerable<int>? zoomLevels = null)
    {
        if (!File.Exists(connectionString.DatabasePath))
        {
            throw new FileNotFoundException($"The sqlite file does not exist: '{connectionString.DatabasePath}'", connectionString.DatabasePath);
        }

        _connectionString = connectionString;

        using var connection = new SQLiteConnection(connectionString);
        Schema = schema ?? ReadSchemaFromDatabase(connection, zoomLevels);

        var provider = GetProvider(connection);

        Attribution = new Attribution($"Source: {provider}"); // Osmdroid does not really provide this. We will just take the provider string and use that for now.
        Name = "Osmdroid"; // placeholder

        if (zoomLevels is null)
        {
            // The tile range should be based on the tiles actually present.
            var zoomLevelsFromDatabase = Schema.Resolutions.Select(r => r.Key);
            _tileRange = ReadTileRangeForEachLevelFromTilesTable(connection, zoomLevelsFromDatabase);
        }
    }

    private static GlobalSphericalMercator ReadSchemaFromDatabase(SQLiteConnection connection, IEnumerable<int>? zoomLevels)
    {
        zoomLevels ??= ReadZoomLevelsFromTilesTable(connection);

        var format = ReadFormat(connection);

        // we have no idea what the extent is and Osmdroid doesn't have that info available readily
        var extent = new Extent(-20037508.342789, -20037508.342789, 20037508.342789, 20037508.342789);

        return new GlobalSphericalMercator(format.ToString(), YAxis.TMS, zoomLevels, extent: extent);
    }

    // we can determine what the min and max is fairly easily.
    private static int[]? ReadZoomLevelsFromTilesTable(SQLiteConnection connection)
    {
        var minIndex = ReadMinIndex(connection);
        int? zoomMin = minIndex is not null ? GetZoomLevel(minIndex.Value) : null;

        if (zoomMin == null) return null;

        var maxIndex = ReadMaxIndex(connection);
        int? zoomMax = maxIndex is not null ? GetZoomLevel(maxIndex.Value) : null;

        if (zoomMax == null) return null;

        var length = zoomMax.Value - zoomMin.Value + 1;
        var levels = new int[length];
        for (var i = 0; i < length; i++) levels[i] = i + zoomMin.Value;

        return levels;
    }

    private static OsmdroidTilesFormat ReadFormat(SQLiteConnection connection)
    {
        var sql = "SELECT \"tile\" FROM tiles ORDER BY key ASC LIMIT 1 ;";
        var bytes = connection.ExecuteScalar<byte[]>(sql);

        if (IsJpeg(bytes)) return OsmdroidTilesFormat.Jpeg;
        if (IsPng(bytes)) return OsmdroidTilesFormat.Png;

        return OsmdroidTilesFormat.Png; // we need a default
    }

    // Raw  : FF D8 FF DB
    // JFIF : FF D8 FF E0
    // EXIF : FF D8 FF E1
    private static bool IsJpeg(byte[] bytes) =>
        bytes is [0xFF, 0xD8, 0xFF, _, ..] && bytes[3] switch
        {
            0xDB => true,
            0xE0 => true,
            0xE1 => true,
            _ => false
        };

    // PNG header = 137 80 78 71 13 10 26 10
    private static bool IsPng(byte[] bytes) => bytes is [137, 80, 78, 71, 13, 10, 26, 10, ..];

    // this takes a XYZ style index and generates a Osmdroid key
    /// <summary>
    /// Calculates the key that a tile has in an Osmdroid archive.
    /// </summary>
    /// <param name="pZoom">The zoom level.</param>
    /// <param name="pX">The column.</param>
    /// <param name="pY">The row, counted from the bottom as in <see cref="YAxis.TMS"/>.</param>
    /// <returns>The value of the 'key' column in the 'tiles' table.</returns>
    public static long ToOsmdroidKey(int pZoom, int pX, int pY)
    {
        var z = (int)(Math.Pow(2, pZoom));
        var y = pY + 1;
        var mY = z - y;

        return (((long)pZoom) << (pZoom * 2)) + (((long)pX) << pZoom) + mY;
    }

    /// <inheritdoc />
    public async Task<byte[]?> GetTileAsync(TileInfo tileInfo)
    {
        var index = tileInfo.Index;

        if (IsTileIndexValid(index))
        {
            byte[] result;
            var cn = new SQLiteAsyncConnection(_connectionString);
            {
                var key = ToOsmdroidKey(index.Level, index.Col, index.Row);
                System.Diagnostics.Debug.WriteLine($"{index.Level}, {index.Row}, {index.Col} => {key}");
                var sql = "SELECT tile FROM \"tiles\" WHERE  key=?;";
                result = await cn.ExecuteScalarAsync<byte[]>(sql, key)
                    .ConfigureAwait(false);
            }

            return result == null || result.Length == 0
                ? null
                : result;
        }

        return null;
    }

    private bool IsTileIndexValid(TileIndex index)
    {
        if (_tileRange == null)
            return true;

        // This is an optimization that makes use of an additional 'map' table which is not part of the spec
        if (_tileRange.TryGetValue(index.Level, out var tileRange))
            return
                tileRange.FirstCol <= index.Col &&
                index.Col <= tileRange.LastCol &&
                tileRange.FirstRow <= index.Row &&
                index.Row <= tileRange.LastRow;
        return false;
    }

    /// <summary>
    /// Gets the minimum key in the database
    /// </summary>
    /// <param name="connection">a valid connection to an osmdroid sqlite format database</param>
    /// <returns>a key, or null</returns>
    private static long? ReadMinIndex(SQLiteConnection connection)
    {
        const string sql = "SELECT min(key) FROM \"tiles\"";
        try
        {
            return connection.ExecuteScalar<long?>(sql);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Gets the maximum key in the database
    /// </summary>
    /// <param name="connection">a valid connection to an osmdroid sqlite format database</param>
    /// <returns>a key, or null</returns>
    private static long? ReadMaxIndex(SQLiteConnection connection)
    {
        const string sql = "SELECT max(key) FROM \"tiles\"";
        try
        {
            return connection.ExecuteScalar<long?>(sql);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Calculates the zoom level from the key that a tile has in an Osmdroid archive.
    /// </summary>
    /// <param name="index">The value of the 'key' column in the 'tiles' table.</param>
    /// <returns>The zoom level, or -1 when it is higher than 18 or the key is not valid.</returns>
    public static int GetZoomLevel(long index)
    {
        for (var i = 0; i < 19; i++)
        {
            if ((index >> (i * 2)) == i)
            {
                return i;
            }
        }

        return -1;
    }

    private static string? GetProvider(SQLiteConnection connection)
    {
        const string sql = "SELECT provider FROM tiles ORDER BY key ASC LIMIT 1 ;";
        try
        {
            return connection.ExecuteScalar<string?>(sql);
        }
        catch (Exception)
        {
            return null;
        }
    }

    // this is identical to the MbTiles version because it is essentially the same data
    private sealed class ZoomLevelMinMax
    {
        public int TileRowMin { get; set; }
        public int TileRowMax { get; set; }
        public int TileColMin { get; set; }
        public int TileColMax { get; set; }

        public TileRange ToTileRange()
        {
            return new TileRange(TileColMin, TileRowMin, TileColMax - TileColMin + 1, TileRowMax - TileRowMin + 1);
        }
    }

    // This is probably even more of a hack than the MbTiles version.
    [Table("tiles")]
    private sealed class KeyQuery // I would rather just user 'int' instead of this class in Query, but can't get it to work
    {
        [Column("key")]
        public int Key { get; set; }

        private int? zoomLevel;
        [Ignore]
        public int ZoomLevel => zoomLevel ??= GetZoomLevel(Key);

        private int? modulo;
        [Ignore]
        public int Modulo => modulo ??= 1 << ZoomLevel;

        private int? x;
        [Ignore]
        public int X => x ??= ((Key >> ZoomLevel) % Modulo);

        private int? y;
        [Ignore]
        public int Y => y ??= (Key % Modulo);
    }

    private static Dictionary<int, TileRange> ReadTileRangeForEachLevelFromTilesTable(SQLiteConnection connection, IEnumerable<int> zoomLevels)
    {
        var tileRange = new Dictionary<int, TileRange>();

        // we need to do this differently than the way MbTiles does it. I don't know if this is optimised, but it does work.

        // get all the keys
        var sql = "select key from tiles;";

        var enumerable = zoomLevels as int[] ?? zoomLevels.ToArray();
        var query = connection.Query<KeyQuery>(sql);

        foreach (var zoomLevel in enumerable)
        {
            // we now need to calc the extents
            var rangeForLevel = query
                .Where(x => x.ZoomLevel == zoomLevel)
                .GroupBy(key => key.ZoomLevel)
                .Select(group => new ZoomLevelMinMax
                {
                    TileColMin = group.Min(t => t.X),
                    TileColMax = group.Max(t => t.X),
                    TileRowMin = group.Min(t => t.Y),
                    TileRowMax = group.Max(t => t.Y)
                }).FirstOrDefault();
            if (rangeForLevel is not null)
            {
                tileRange.Add(zoomLevel, rangeForLevel.ToTileRange());
            }
        }

        return tileRange;
    }
}
