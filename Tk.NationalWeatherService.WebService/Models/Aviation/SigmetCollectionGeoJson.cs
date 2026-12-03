using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class SigmetCollectionGeoJson : FeatureCollection<SigmetGeoJson, NwsGeometries, Sigmet>
{
    public SigmetCollectionGeoJson(IList<SigmetGeoJson> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public ContextValue ContextValue { get; init; }
}
