// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

// This file was created by Felix Obermaier (www.ivv-aachen.de) 2011.
// Merged TileSource, Provider and Cache into MbTilesTileSource. PDD, 2017.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BruTile.Predefined;
using SQLite;

namespace BruTile.MbTiles;

/// <summary>
/// A tile source that reads tiles from an MBTiles file, a sqlite database with tiles, for maps that work without a
/// connection.
/// </summary>
/// <remarks>
/// MBTiles files number the rows upwards (<see cref="YAxis.TMS"/>). When you get the tiles from <see cref="Schema"/> this
/// goes well by itself. When you create a <see cref="TileIndex"/> yourself, the row has to be counted from the bottom.
/// </remarks>
/// <seealso href="https://www.mapbox.com/developers/mbtiles/"/>
public class MbTilesTileSource : ILocalTileSource
{
    /// <summary>
    /// Tells if the tiles are a map of their own or an overlay. It comes from the constructor or, when it was not passed there,
    /// from the metadata of the file.
    /// </summary>
    public MbTilesType Type { get; }
    /// <summary>
    /// The 'version' value in the metadata of the file: the version of the tiles, not of the MBTiles format. It is null
    /// when the metadata does not have it, and empty when the file has no metadata table.
    /// </summary>
    public string Version { get; }
    /// <summary>
    /// The 'description' value in the metadata of the file: a description of the tiles. It is null when the metadata
    /// does not have it, and empty when the file has no metadata table.
    /// </summary>
    public string Description { get; }
    /// <summary>
    /// The 'json' value in the metadata of the file: extra information as JSON, which files with vector tiles use for
    /// their layers. It is null when the metadata does not have it, and empty when the file has no metadata table.
    /// </summary>
    public string Json { get; }
    /// <summary>
    /// The 'compression' value in the metadata of the file, which some writers add. It is not a part of the MBTiles
    /// specification 1.3. BruTile does not decompress tiles. It is null when the metadata does not have it, and empty
    /// when the file has no metadata table.
    /// </summary>
    public string Compression { get; }

    private readonly SQLiteConnectionString _connectionString;
    private readonly Dictionary<int, TileRange>? _tileRange;

    /// <summary>
    /// Opens an MBTiles file and reads its metadata.
    /// </summary>
    /// <param name="connectionString">The connection string of the file, for example
    /// <c>new SQLiteConnectionString("world.mbtiles", false)</c>.</param>
    /// <param name="schema">The tile schema of the file. Null, the default, means that it is made from the metadata: a
    /// <see cref="GlobalSphericalMercator"/> with the format, bounds and zoom levels of the file. When you pass a schema, that
    /// information in the file is ignored. Its <see cref="ITileSchema.YAxis"/> has to be <see cref="YAxis.TMS"/>.</param>
    /// <param name="type">Tells if the tiles are a map of their own or an overlay. <see cref="MbTilesType.None"/> means that it is
    /// read from the file.</param>
    /// <param name="determineZoomLevelsFromTilesTable">True means that the zoom levels are the ones for which the file has tiles.
    /// This can take long when there are many tiles. False, the default, means that they come from 'minzoom' and 'maxzoom' in the
    /// metadata, or are 0 to 19 when these are not there. It has no effect when you pass a <paramref name="schema"/>.</param>
    /// <param name="determineTileRangeFromTilesTable">True means that the lowest and highest column and row of each zoom level are
    /// looked up in the file. A request for a tile outside that range is then faster, because it does not go to the database, but
    /// opening a large file can take long. The default is false.</param>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="SQLiteException">The file has no metadata table. This is only a problem when you do not pass
    /// both a <paramref name="schema"/> and a <paramref name="type"/>.</exception>
    public MbTilesTileSource(SQLiteConnectionString connectionString, ITileSchema? schema = null, MbTilesType type = MbTilesType.None,
        bool determineZoomLevelsFromTilesTable = false, bool determineTileRangeFromTilesTable = false)
    {
        if (!File.Exists(connectionString.DatabasePath))
            throw new FileNotFoundException($"The mbtiles file does not exist: '{connectionString.DatabasePath}'", connectionString.DatabasePath);

        _connectionString = connectionString;

        using var connection = new SQLiteConnection(connectionString);
        Schema = schema ?? ReadSchemaFromDatabase(connection, determineZoomLevelsFromTilesTable);
        Type = type == MbTilesType.None ? ReadType(connection) : type;
        Version = ReadString(connection, "version");
        Attribution = new Attribution(ReadString(connection, "attribution"));
        Description = ReadString(connection, "description");
        Name = ReadString(connection, "name");
        Json = ReadString(connection, "json");
        Compression = ReadString(connection, "compression");

        if (determineTileRangeFromTilesTable)
        {
            // The tile range should be based on the tiles actually present. 
            var zoomLevelsFromDatabase = Schema.Resolutions.Select(r => r.Key);
            _tileRange = ReadTileRangeForEachLevelFromTilesTable(connection, zoomLevelsFromDatabase);
        }
    }

    private static GlobalSphericalMercator ReadSchemaFromDatabase(SQLiteConnection connection, bool determineZoomLevelsFromTilesTable)
    {
        // ReadZoomLevels can return null. This is no problem. GlobalSphericalMercator will initialize with default values
        var zoomLevels = ReadZoomLevels(connection);

        var format = ReadFormat(connection);
        var extent = ReadExtent(connection);

        if (determineZoomLevelsFromTilesTable)
            zoomLevels = ReadZoomLevelsFromTilesTable(connection);

        return new GlobalSphericalMercator(format.ToString(), YAxis.TMS, zoomLevels, extent: extent);
    }

    private static int[]? ReadZoomLevels(SQLiteConnection connection)
    {
        var zoomMin = ReadInt(connection, "minzoom");
        if (zoomMin == null)
            return null;
        var zoomMax = ReadInt(connection, "maxzoom");
        if (zoomMax == null)
            return null;

        var length = zoomMax.Value - zoomMin.Value + 1;
        var levels = new int[length];
        for (var i = 0; i < length; i++)
            levels[i] = i + zoomMin.Value;

        return levels;
    }

    private static string ReadString(SQLiteConnection connection, string name)
    {
        const string sql = "SELECT \"value\" FROM metadata WHERE \"name\"=?;";
        try
        {
            return connection.ExecuteScalar<string>(sql, name);
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static int? ReadInt(SQLiteConnection connection, string name)
    {
        const string sql = "SELECT \"value\" FROM metadata WHERE \"name\"=?;";
        try
        {
            return connection.ExecuteScalar<int?>(sql, name);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static Extent ReadExtent(SQLiteConnection connection)
    {
        const string sql = "SELECT \"value\" FROM metadata WHERE \"name\"=?;";
        try
        {

            var extentString = connection.ExecuteScalar<string>(sql, "bounds");
            var components = extentString.Split(',');
            var extent = new Extent(
                double.Parse(components[0], NumberFormatInfo.InvariantInfo),
                double.Parse(components[1], NumberFormatInfo.InvariantInfo),
                double.Parse(components[2], NumberFormatInfo.InvariantInfo),
                double.Parse(components[3], NumberFormatInfo.InvariantInfo)
                );

            return ToMercator(extent);

        }
        catch (Exception)
        {
            return new Extent(-20037508.342789, -20037508.342789, 20037508.342789, 20037508.342789);
        }
    }

    private static Extent ToMercator(Extent extent)
    {
        var minX = extent.MinX;
        var minY = extent.MinY;
        ToMercator(ref minX, ref minY);
        var maxX = extent.MaxX;
        var maxY = extent.MaxY;
        ToMercator(ref maxX, ref maxY);

        return new Extent(minX, minY, maxX, maxY);
    }

    private static void ToMercator(ref double mercatorXLon, ref double mercatorYLat)
    {
        if ((Math.Abs(mercatorXLon) > 180 || Math.Abs(mercatorYLat) > 90))
            return;

        var num = mercatorXLon * 0.017453292519943295;
        var x = 6378137.0 * num;
        var a = mercatorYLat * 0.017453292519943295;

        mercatorXLon = x;
        mercatorYLat = 3189068.5 * Math.Log((1.0 + Math.Sin(a)) / (1.0 - Math.Sin(a)));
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
                var sql = "SELECT tile_data FROM \"tiles\" WHERE zoom_level=? AND tile_row=? AND tile_column=?;";
                result = await cn.ExecuteScalarAsync<byte[]>(sql, index.Level, index.Row, index.Col)
                    .ConfigureAwait(false);
            }

            return result == null || result.Length == 0
                ? null
                : result;
        }
        return null;
    }

    private static int[] ReadZoomLevelsFromTilesTable(SQLiteConnection connection)
    {
        // Note: This can be slow
        var sql = "select distinct zoom_level as level from tiles";
        var zoomLevelsObjects = connection.Query<ZoomLevel>(sql);
        var zoomLevels = zoomLevelsObjects.Select(z => z.Level).ToArray();
        return zoomLevels;
    }

    [Table("tiles")]
    private class ZoomLevel // I would rather just user 'int' instead of this class in Query, but can't get it to work
    {
        [Column("level")]
        public int Level { get; set; }
    }

    private static Dictionary<int, TileRange> ReadTileRangeForEachLevelFromTilesTable(SQLiteConnection connection, IEnumerable<int> zoomLevels)
    {
        var tableName = "tiles";
        var tileRange = new Dictionary<int, TileRange>();
        foreach (var zoomLevel in zoomLevels)
        {
            var sql = $"select min(tile_column) AS tc_min, max(tile_column) AS tc_max, min(tile_row) AS tr_min, max(tile_row) AS tr_max from {tableName} where zoom_level = {zoomLevel};";
            var rangeForLevel = connection.Query<ZoomLevelMinMax>(sql).First();
            tileRange.Add(zoomLevel, rangeForLevel.ToTileRange());
        }
        return tileRange;
    }

    private static MbTilesFormat ReadFormat(SQLiteConnection connection)
    {
        var sql = "SELECT \"value\" FROM metadata WHERE \"name\"='format';";
        var formatString = connection.ExecuteScalar<string>(sql);
        if (Enum.TryParse<MbTilesFormat>(formatString, true, out var format))
            return format;
        return MbTilesFormat.Png;
    }

    private static MbTilesType ReadType(SQLiteConnection connection)
    {
        var sql = "SELECT \"value\" FROM metadata WHERE \"name\"='type';";
        var typeString = connection.ExecuteScalar<string>(sql);
        if (Enum.TryParse<MbTilesType>(typeString, true, out var type))
            return type;
        return MbTilesType.BaseLayer;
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
    /// <inheritdoc />
    public ITileSchema Schema { get; }
    /// <summary>
    /// The 'name' value in the metadata of the file. It is null when the metadata does not have it, and empty when the
    /// file has no metadata table.
    /// </summary>
    public string Name { get; }
    /// <summary>
    /// The attribution. The text is the 'attribution' value in the metadata of the file, which is null when the
    /// metadata does not have it, and empty when the file has no metadata table. You can set another one.
    /// </summary>
    public Attribution Attribution { get; set; }

    [Table("tiles")]
    private class ZoomLevelMinMax
    {
        [Column("tr_min")]
        public int TileRowMin { get; set; }
        [Column("tr_max")]
        public int TileRowMax { get; set; }
        [Column("tc_min")]
        public int TileColMin { get; set; }
        [Column("tc_max")]
        public int TileColMax { get; set; }
        // ReSharper restore UnusedAutoPropertyAccessor.Local

        public TileRange ToTileRange()
        {
            return new TileRange(TileColMin, TileRowMin, TileColMax - TileColMin + 1, TileRowMax - TileRowMin + 1);
        }
    }
}
