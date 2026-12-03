using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class ActiveAlertCollectionGeoJson : FeatureCollection<AlertGeoJson, NwsGeometries, Alert>
{
    public ActiveAlertCollectionGeoJson(IList<AlertGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public required ContextValue Context { get; init; }
    public required string Title { get; init; }
    public required DateTimeOffset Updated { get; init; }
}
