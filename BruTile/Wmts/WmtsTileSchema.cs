// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;

namespace BruTile.Wmts;

/// <summary>
/// The tile schema of a layer of a WMTS service. <see cref="WmtsCapabilitiesParser"/> creates it from the capabilities
/// document. You can not create one yourself.
/// </summary>
/// <remarks>
/// The zoom levels are numbered from 0, the level with the least detail. They are not the names that the service uses for its
/// levels, which can be any text.
/// <para>
/// The origin of each level always has X as the longitude or the easting and Y as the latitude or the northing, also
/// for a coordinate system that has the latitude first, such as EPSG:4326. For <see cref="Extent"/> this depends on the
/// <c>axisOrder</c> argument of <see cref="WmtsCapabilitiesParser.Parse"/>. Each level has its own origin and its own
/// number of columns and rows, see <see cref="Resolution"/>.
/// </para>
/// </remarks>
public class WmtsTileSchema : ITileSchema
{
    /// <summary>
    /// Creates an instance of this class
    /// </summary>
    internal WmtsTileSchema()
    {
        Resolutions = new Dictionary<int, Resolution>();
        YAxis = YAxis.OSM;
    }

    /// <summary>
    /// The layer and the tile matrix set together, as 'layer(tileMatrixSet)'. Tile sources that only differ in style or format have
    /// the same identifier.
    /// </summary>
    public string Identifier => Layer + "(" + TileMatrixSet + ")";

    /// <summary>
    /// The identifier of the layer, which the service uses in its URLs. To show the layer to a user take
    /// <see cref="Title"/>.
    /// </summary>
    public string Layer { get; set; }

    /// <summary>
    /// The title of the layer, to show to a user. It is null when the document has no title for the layer.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// The identifier of the tile matrix set: the way in which the service divides the layer into tiles. A layer can have
    /// several, for example for different coordinate systems.
    /// </summary>
    public string TileMatrixSet { get; set; }

    /// <summary>
    /// The coordinate system of the schema, split into its parts. <see cref="Srs"/> has the same as text.
    /// </summary>
    public CrsIdentifier SupportedSRS { get; internal set; }

    /// <summary>
    /// The identifier of the style of the layer, for example 'default'.
    /// </summary>
    public string Style { get; private set; }

    /// <summary>
    /// Creates a copy of this schema with <see cref="Format"/> set to <paramref name="format"/>
    /// </summary>
    /// <param name="title">The layer title</param>
    /// <param name="layer">The layer identifier</param>
    /// <param name="abstract">A description for the layers content</param>
    /// <param name="tileMatrixSet">The TileMatrixSet identifier</param>
    /// <param name="style">The style identifier</param>
    /// <param name="format">The format used for this style</param>
    /// <returns>A tile schema</returns>
    internal WmtsTileSchema CreateSpecific(string title, string layer, string @abstract, string tileMatrixSet, string style, string format)
    {
        if (string.IsNullOrEmpty(layer))
            throw new ArgumentNullException(nameof(layer));
        if (string.IsNullOrEmpty(tileMatrixSet))
            throw new ArgumentNullException(nameof(tileMatrixSet));
        if (string.IsNullOrEmpty(format))
            throw new ArgumentNullException(nameof(format));

        @abstract ??= string.Empty;
        if (string.IsNullOrEmpty(style)) style = "null";

        if (!format.StartsWith("image/"))
            throw new ArgumentException("Not an image mime type");

        var res = new WmtsTileSchema
        {
            YAxis = YAxis,
            Extent = new Extent(Extent.MinX, Extent.MinY, Extent.MaxX, Extent.MaxY),
            Title = title,
            Layer = layer,
            Abstract = @abstract,
            TileMatrixSet = tileMatrixSet,
            Style = style,
            Format = format,
            Name = Name,
            Srs = Srs,
            SupportedSRS = SupportedSRS
        };

        foreach (var resolution in Resolutions) res.Resolutions.Add(resolution);

        return res;
    }

    /// <summary>
    /// The description of the layer. It is empty when the document has none.
    /// </summary>
    public string Abstract { get; private set; }

    /// <summary>
    /// The name of the schema. It is the identifier of the tile matrix set, so schemas of different layers can have the same
    /// name.
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// The identifier of the coordinate system as it is in the document, for example 'urn:ogc:def:crs:EPSG::3857' or
    /// 'EPSG:3857'. The only change is that the parser corrects the version '6.18:3', which some documents have, to
    /// '6.18.3'. Compare the parts of <see cref="SupportedSRS"/> instead of this text.
    /// </summary>
    public string Srs { get; set; }

    /// <summary>
    /// The area for which the schema has tiles, in map units. It is the bounding box of the tile matrix set. When the
    /// document has none, or when that box has another coordinate system than the tile matrix set, it is the area of
    /// all tiles of the level with the most detail. The layer itself can cover a smaller area.
    /// </summary>
    public Extent Extent { get; set; }

    /// <summary>
    /// The image format of the tiles as a MIME type, for example 'image/png'.
    /// </summary>
    public string Format { get; set; }

    /// <summary>
    /// The direction in which the rows are numbered. For WMTS this is always <see cref="BruTile.YAxis.OSM"/>: row 0 is at the
    /// top.
    /// </summary>
    public YAxis YAxis { get; set; }

    /// <summary>
    /// The zoom levels of the schema. The key is the zoom level. Level 0 has the least detail.
    /// </summary>
    /// <remarks>
    /// <see cref="Resolution.UnitsPerPixel"/> is calculated from the scale denominator in the document. For this WMTS uses a pixel
    /// of 0.28 millimeter and the unit of the coordinate system, see <see cref="CrsUnitOfMeasureRegistry"/>.
    /// </remarks>
    public IDictionary<int, Resolution> Resolutions { get; set; }

    /// <inheritdoc />
    public int GetTileWidth(int level)
    {
        return Resolutions[level].TileWidth;
    }

    /// <inheritdoc />
    public int GetTileHeight(int level)
    {
        return Resolutions[level].TileHeight;
    }

    /// <inheritdoc />
    public double GetOriginX(int level)
    {
        return Resolutions[level].Left;
    }

    /// <inheritdoc />
    public double GetOriginY(int level)
    {
        return Resolutions[level].Top;
    }

    /// <inheritdoc />
    public long GetMatrixWidth(int level)
    {
        return Resolutions[level].MatrixWidth;
    }

    /// <inheritdoc />
    public long GetMatrixHeight(int level)
    {
        return Resolutions[level].MatrixHeight;
    }

    /// <inheritdoc />
    public IEnumerable<TileInfo> GetTileInfos(Extent extent, double unitsPerPixel)
    {
        var level = Utilities.GetNearestLevel(Resolutions, unitsPerPixel);
        return GetTileInfos(extent, level);
    }

    /// <inheritdoc />
    public IEnumerable<TileInfo> GetTileInfos(Extent extent, int level)
    {
        return TileSchema.GetTileInfos(this, extent, level);
    }

    /// <inheritdoc />
    public Extent GetExtentOfTilesInView(Extent extent, int level)
    {
        return TileSchema.GetExtentOfTilesInView(this, extent, level);
    }

    /// <inheritdoc />
    /// <returns>Always 0, because the origin of a WMTS level is the corner of its first tile.</returns>
    public int GetMatrixFirstCol(int level)
    {
        return 0; // Always zero because WMTS can not have a discrepancy between schema origin and bounding box origin
    }

    /// <inheritdoc />
    /// <returns>Always 0, because the origin of a WMTS level is the corner of its first tile.</returns>
    public int GetMatrixFirstRow(int level)
    {
        return 0; // Always zero because WMTS can not have a discrepancy between schema origin and bounding box origin
    }

    /// <summary>
    /// The name that the service uses for each zoom level. It is empty in the schemas of the tile sources that
    /// <see cref="WmtsCapabilitiesParser.Parse"/> gives. This is a known shortcoming, so do not build on it. Those tile
    /// sources do use the right names in their URLs.
    /// </summary>
    public IDictionary<int, string> LevelToIdentifier { get; set; } = new Dictionary<int, string>();
}
