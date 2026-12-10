using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Stations;

public sealed class ObservationStationCollectionGeoJson : GeoJsonFeatureCollection<ObservationStationGeoJson, GeoJsonGeometry, ObservationStation>, IJsonLdContext
{
    public ObservationStationCollectionGeoJson(IList<ObservationStationGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public required IReadOnlyList<string> ObservationStations { get; init; }
    public required Pagination Pagination { get; init; }
}
