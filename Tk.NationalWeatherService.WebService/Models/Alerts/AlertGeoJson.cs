using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class AlertGeoJson : GeoJsonFeature<GeoJsonGeometry, Alert>, IJsonLdContext
{
    public AlertGeoJson(GeoJsonGeometry geometry, Alert properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
}
