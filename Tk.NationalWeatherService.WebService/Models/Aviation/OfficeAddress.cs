using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class OfficeAddress : IJsonLdType
{
    [JsonPropertyName(JsonLdPropertyNames.Type)]
    public required string Type { get; init; }
    public required string StreetAddress { get; init; }
    public required string AddressLocality { get; init; }
    public required string AddressRegion { get; init; }
    public required string PostalCode { get; init; }
}
