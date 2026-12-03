using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class OfficeAddress
{
    [JsonPropertyName("@type")]
    public required string Type { get; init; }
    public required string StreetAddress { get; init; }
    public required string AddressLocality { get; init; }
    public required string AddressRegion { get; init; }
    public required string PostalCode { get; init; }
}
