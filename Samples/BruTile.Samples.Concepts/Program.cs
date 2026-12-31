// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace BruTile.Samples.Concepts;

/// <summary>
/// The code of the pages 'Tile schemas', 'Caches', 'MBTiles', 'WMTS', 'TMS' and 'WMS and WMS-C' of the documentation.
/// It runs without a network.
/// </summary>
/// <remarks>
/// The pages include the sections between the '--8&lt;-- [start:name]' and '--8&lt;-- [end:name]' comments, so a change
/// here changes the documentation. When the output changes, update the output on the page too.
/// </remarks>
internal class Program
{
    private static async Task Main()
    {
        // The samples use relative paths and show numbers. Make both independent of where and how this is started.
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("== Tile schemas ==");
        TileSchemaSample.Run();
        Console.WriteLine();
        Console.WriteLine("== Caches ==");
        await CacheSample.RunAsync();
        Console.WriteLine();
        Console.WriteLine("== MBTiles ==");
        await MbTilesSample.RunAsync();
        Console.WriteLine();
        Console.WriteLine("== WMTS ==");
        await WmtsSample.RunAsync();
        Console.WriteLine();
        Console.WriteLine("== TMS ==");
        await TmsSample.RunAsync();
        Console.WriteLine();
        Console.WriteLine("== WMS and WMS-C ==");
        await WmsSample.RunAsync();
    }
}
