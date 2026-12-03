using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisory : IJsonLdContext
{
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public required string Id { get; init; }
    public DateTimeOffset IssueTime { get; init; }
    public CenterWeatherServiceUnitIdValues Cwsu { get; init; }
    public int Sequence { get; init; }
    public DateTimeOffset Start { get; init; }
    public DateTimeOffset End { get; init; }
    public required string ObservedProperty { get; init; }
    public required string Text { get; init; }
}
