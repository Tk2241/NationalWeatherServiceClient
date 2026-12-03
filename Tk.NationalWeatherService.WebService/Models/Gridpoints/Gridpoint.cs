using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class Gridpoint : IJsonLdContext, IJsonLdId, IJsonLdType
{
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public string? Geometry { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Id)]
    public required Uri Id { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Type)]
    public required string Type { get; init; }
    public DateTimeOffset UpdateTime { get; init; }
    public Iso8601Interval ValidTimes { get; init; }
    public required QuantitativeValue Elevation { get; init; }
    public required Uri ForecastOffice { get; init; }
    public required string GridId { get; init; }
    public int GridX { get; init; }
    public int GridY { get; init; }
    public required QuantitativeValueLayer<WeatherQuantitativeValues> Weather { get; init; }
    public required QuantitativeValueLayer<HazardsQuantitativeValues> Hazards { get; init; }

    [JsonExtensionData]
    public required IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; init; }
}
