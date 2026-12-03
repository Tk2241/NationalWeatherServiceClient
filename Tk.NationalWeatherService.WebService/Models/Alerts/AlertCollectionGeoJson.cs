using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class AlertCollectionGeoJson : FeatureCollection<AlertGeoJson, NwsGeometries, Alert>
{
    public AlertCollectionGeoJson(IList<AlertGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public required ContextValue Context { get; init; }
    public required string Title { get; init; }
    public required DateTimeOffset Updated { get; init; }
    public required AlertPagination Pagination { get; init; }
}

