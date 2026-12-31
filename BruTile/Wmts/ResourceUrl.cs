// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

namespace BruTile.Wmts;

/// <summary>
/// A URL template of a WMTS service, for <see cref="WmtsUrlBuilder"/>.
/// </summary>
public class ResourceUrl
{
    /// <summary>
    /// The format of what the URL gives, as a MIME type, for example 'image/png'. <see cref="WmtsUrlBuilder"/> does not use
    /// it.
    /// </summary>
    public string Format { get; set; }
    /// <summary>
    /// What the URL gives. For tiles this is 'tile'. <see cref="WmtsUrlBuilder"/> does not use it.
    /// </summary>
    public string ResourceType { get; set; }
    /// <summary>
    /// The URL with tags, for example 'https://example.com/{TileMatrix}/{TileRow}/{TileCol}.png'. See
    /// <see cref="WmtsUrlBuilder"/> for the tags.
    /// </summary>
    public string Template { get; set; }
}
