// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using BruTile.Predefined;
using BruTile.Samples.Common.Samples;

namespace BruTile.Demo;

public partial class MainWindow
{
    private Action? _showSelectedTileSource;

    public MainWindow()
    {
        InitializeComponent();

        MapControl.FetchFailed += (_, exception) => ShowMessage(ToMessage(exception));
        // Show the selected tile source again with the new key, so that there is no need to select it again.
        ApiKey.TextChanged += (_, _) => _showSelectedTileSource?.Invoke();

        foreach (var knownTileSource in GetKnownTileSourceValues())
        {
            // The library knows which sources need an API key, so the demo can say so before the map stays empty.
            var requiresApiKey = KnownTileSources.RequiresApiKey(knownTileSource);
            var name = requiresApiKey ? $"{knownTileSource} (API key required)" : knownTileSource.ToString();
            Layers.Children.Add(ToRadioButton(name, () => KnownTileSources.Create(knownTileSource, GetApiKey()), requiresApiKey));
        }

        Layers.Children.Add(ToRadioButton("Michelin WMTS", MichelinWmtsSample.Create));
        Layers.Children.Add(ToRadioButton("Google Maps", GoogleMapsSample.Create));
        Layers.Children.Add(ToRadioButton("Google Terrain", GoogleMapsTerrainSample.Create));
        Layers.Children.Add(ToRadioButton("WMS called through tile schema", TileSourceForWmsSample.Create));
        Layers.Children.Add(ToRadioButton("Here Maps", HereMapsSample.Create));
        Layers.Children.Add(ToRadioButton("Lantmateriet Topowebb", () => LantmaterietTopowebbSample.CreateAsync().Result));
        Layers.Children.Add(ToRadioButton("World MbTiles", MbTilesSample.Create));
    }

    private RadioButton ToRadioButton(string name, Func<ITileSource> func, bool requiresApiKey = false)
    {
        var radioButton = new RadioButton
        {
            Content = name
        };
        radioButton.Checked += (_, _) =>
        {
            _showSelectedTileSource = () =>
            {
                ShowMessage(requiresApiKey && GetApiKey() is null ? ApiKeyMissingMessage : null);
                MapControl.SetTileSource(func());
            };
            _showSelectedTileSource();
        };

        return radioButton;
    }

    private const string ApiKeyMissingMessage =
        "This tile source needs an API key of its tile service. BruTile has no API keys of its own. " +
        "Get a key from the tile service and type it in the box on the left.";

    private string? GetApiKey()
    {
        return string.IsNullOrWhiteSpace(ApiKey.Text) ? null : ApiKey.Text.Trim();
    }

    private void ShowMessage(string? message)
    {
        Message.Text = message ?? string.Empty;
        Message.Visibility = message is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private static string ToMessage(Exception exception)
    {
        // A tile service answers 401 or 403 when the API key is missing or not valid.
        if (exception is HttpRequestException { StatusCode: HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden } refused)
            return $"The tile service refused the request ({(int)refused.StatusCode!} {refused.StatusCode}). {ApiKeyMissingMessage}";

        return $"A tile could not be fetched: {exception.Message}";
    }

    private static KnownTileSource[] GetKnownTileSourceValues()
    {
        return
        [
            KnownTileSource.OpenStreetMap,
            KnownTileSource.OpenCycleMap,
            KnownTileSource.OpenCycleMapTransport,
            KnownTileSource.BingAerial,
            KnownTileSource.BingHybrid,
            KnownTileSource.BingRoads,
            KnownTileSource.BingAerialStaging,
            KnownTileSource.BingHybridStaging,
            KnownTileSource.BingRoadsStaging,
            KnownTileSource.StamenToner,
            KnownTileSource.StamenTonerLite,
            KnownTileSource.StamenWatercolor,
            KnownTileSource.StamenTerrain,
            KnownTileSource.EsriWorldTopo,
            KnownTileSource.EsriWorldPhysical,
            KnownTileSource.EsriWorldShadedRelief,
            KnownTileSource.EsriWorldReferenceOverlay,
            KnownTileSource.EsriWorldTransportation,
            KnownTileSource.EsriWorldBoundariesAndPlaces,
            KnownTileSource.EsriWorldDarkGrayBase,
            KnownTileSource.BKGTopPlusColor,
            KnownTileSource.BKGTopPlusGrey,
            KnownTileSource.HereNormal,
            KnownTileSource.HereSatellite,
            KnownTileSource.HereHybrid,
            KnownTileSource.HereTerrain
        ];
    }
}
