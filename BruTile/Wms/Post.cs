// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The address for requests with HTTP POST.
/// </summary>
public class Post : DCPTypeElement
{
    /// <summary>
    /// Creates an object without an address.
    /// </summary>
    public Post()
        : base("Post")
    { }

    /// <summary>
    /// Reads the element 'Post' of a capabilities document.
    /// </summary>
    public Post(XElement node, string @namespace)
        : base("Post", node, @namespace)
    { }
}
