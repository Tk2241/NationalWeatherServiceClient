using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class Office : IJsonLdContext, IJsonLdType, IJsonLdId
{
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public required ContextValue Context { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Type)]
    public required string Type { get; init; }
    [JsonPropertyName(JsonLdPropertyNames.Id)]
    public required Uri JsonLdId { get; init; }
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required OfficeAddress Address { get; init; }
    public required string Telephone { get; init; }
    public required string FaxNumber { get; init; }
    public required string Email { get; init; }
    public required Uri SameAs { get; init; }
    public required string NwsRegion { get; init; }
    public required Uri ParentOrganization { get; init; }
    public required IReadOnlyList<Uri> ResponsibleCounties { get; init; }
    public required IReadOnlyList<Uri> ResponsibleForecastZones { get; init; }
    public required IReadOnlyList<Uri> ResponsibleFireZones { get; init; }
    public required IReadOnlyList<Uri> ApprovedObservationStations { get; init; }

    Uri IJsonLdId.Id
    {
        get => JsonLdId;
        init => JsonLdId = value;
    }
}
