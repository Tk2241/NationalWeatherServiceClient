using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Converters;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Stations;

public sealed class ObservationStation : IJsonLdContext, IJsonLdId, IJsonLdType
{
    [JsonPropertyName(JsonLdPropertyNames.Type)]
    public required string Type { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Type)]
    public required Uri Id { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public string? Geometry { get; init; }
    public required QuantitativeValue Elevation { get; init; }
    public required string StationIdentifier { get; init; }
    public required string Name { get; init; }
    [JsonConverter(typeof(TimeZoneJsonConverter))]
    public required TimeZoneInfo TimeZone { get; init; }
    public required string Provider { get; init; }
    public required string SubProvider { get; init; }
    public required Uri Forecast { get; init; }
    public required Uri County { get; init; }
    public required Uri FireWeatherZone { get; init; }
    public required QuantitativeValue Distance { get; init; }
    public required QuantitativeValue Bearing { get; init; }
}
