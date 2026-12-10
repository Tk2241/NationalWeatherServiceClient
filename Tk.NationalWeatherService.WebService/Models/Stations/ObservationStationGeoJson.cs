using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Stations;

public sealed class ObservationStationGeoJson : GeoJsonFeature<GeoJsonGeometry, ObservationStation>, IJsonLdContext
{
    public ObservationStationGeoJson(GeoJsonGeometry geometry, ObservationStation properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
}
