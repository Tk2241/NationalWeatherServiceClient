using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class AlertGeoJson : Feature<NwsGeometries, Alert>
{
    public AlertGeoJson(NwsGeometries geometry, Alert properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public ContextValue Context { get; set; }
}
