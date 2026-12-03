using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class SigmetGeoJson : Feature<NwsGeometries, Sigmet>
{
    public SigmetGeoJson(NwsGeometries geometry, Sigmet properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public ContextValue Context { get; init; }
}
