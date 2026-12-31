// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System.Xml.Linq;

namespace BruTile.Wms;

/// <summary>
/// The address for requests with HTTP GET.
/// </summary>
public class Get : DCPTypeElement
{
    /// <summary>
    /// Creates an object without an address.
    /// </summary>
    public Get()
        : base("Get")
    { }

    /// <summary>
    /// Reads the element 'Get' of a capabilities document.
    /// </summary>
    public Get(XElement node, string @namespace)
        : base("Get", node, @namespace)
    { }
}
