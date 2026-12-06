using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisoryGeoJson : GeoJsonFeature<GeoJsonGeometry, CenterWeatherAdvisory>, IJsonLdContext
{
    public CenterWeatherAdvisoryGeoJson(GeoJsonGeometry geometry, CenterWeatherAdvisory properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public required ContextValue Context { get; init; }
}
