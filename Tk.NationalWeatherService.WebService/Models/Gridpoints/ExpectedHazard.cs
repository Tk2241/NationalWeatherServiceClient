using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class ExpectedHazard
{
    public required string Phenomenon { get; init; }
    public required string Significance { get; init; }
    [JsonNamingPolicy(JsonKnownNamingPolicy.SnakeCaseLower)]
    public int EventNumber { get; set; }
}
