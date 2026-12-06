using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisoryCollectionGeoJson : GeoJsonFeatureCollection<CenterWeatherAdvisoryGeoJson, GeoJsonGeometry, CenterWeatherAdvisory>, IJsonLdContext
{
    public CenterWeatherAdvisoryCollectionGeoJson(IList<CenterWeatherAdvisoryGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
}
