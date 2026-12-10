using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class Gridpoint12hForecastGeoJson : GeoJsonFeature<GeoJsonGeometry, Gridpoint12hForecast>, IJsonLdContext
{
    public Gridpoint12hForecastGeoJson(GeoJsonGeometry geometry, Gridpoint12hForecast properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
}
