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

    /// <summary>
    /// Gets the data layer for a forecast property.
    /// </summary>
    /// <param name="propertyName">The name of the property to get.</param>
    /// <returns><see cref="GridpointQuantitativeValueLayer"/> if found, or <see langword="null"/> if not found.</returns>
    /// <exception cref="JsonException">Thrown if property value is not a valid object.</exception>
    public GridpointQuantitativeValueLayer? GetDataLayerForProperty(string propertyName)
    {
        if (!AdditionalProperties.TryGetValue(propertyName, out JsonElement element))
        {
            return null;
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException($"{propertyName} value must be an object.");
        }

        return element.Deserialize(NationalWeatherServiceJsonSerializerContext.Default.GridpointQuantitativeValueLayer);
    }
}
