using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class SigmetCollectionGeoJson : GeoJsonFeatureCollection<SigmetGeoJson, GeoJsonGeometry, Sigmet>, IJsonLdContext
{
    public SigmetCollectionGeoJson(IList<SigmetGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
}
