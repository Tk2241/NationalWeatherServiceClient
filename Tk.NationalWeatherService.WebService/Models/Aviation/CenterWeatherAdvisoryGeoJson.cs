using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Features;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisoryGeoJson : Feature<NwsGeometries, CenterWeatherAdvisory>
{
    public CenterWeatherAdvisoryGeoJson(NwsGeometries geometry, CenterWeatherAdvisory properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }

    [JsonPropertyName("@context")]
    public required ContextValue Context { get; init; }
}
