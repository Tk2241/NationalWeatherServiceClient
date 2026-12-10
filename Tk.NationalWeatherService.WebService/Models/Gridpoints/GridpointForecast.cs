using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public closed class GridpointForecast<TPeriod> : IJsonLdContext
    where TPeriod : ForecastPeriod
{
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public string? Geometry { get; init; }
    public GridpointForecastUnits Units { get; init; }
    public required string ForecastGenerator { get; init; }
    public DateTimeOffset GeneratedAt { get; init; }
    public DateTimeOffset UpdateTime { get; init; }
    public Iso8601Interval ValidTimes { get; init; }
    public required QuantitativeValue Elevation { get; init; }
    public required IReadOnlyList<TPeriod> Periods { get; init; }
}

public sealed class Gridpoint12hForecast : GridpointForecast<Gridpoint12hForecastPeriod>;
public sealed class GridpointHourlyForecast : GridpointForecast<GridpointHourlyForecastPeriod>;