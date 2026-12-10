namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public closed class ForecastPeriod
{
    public int Number { get; init; }
    public required string Name { get; init; }
    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public bool IsDaytime { get; init; }
    public required QuantitativeValue Temperature { get; init; }
    public TemperatureTrendValues? TemperatureTrend { get; init; }
    public required QuantitativeValue ProbabilityOfPrecipitation { get; init; }
    public required QuantitativeValue WindSpeed { get; init; }
    public QuantitativeValue? WindGust { get; init; }
    public WindDirectionValues WindDirection { get; init; }
    public required string ShortForecast { get; init; }
    public required string DetailedForecast { get; init; }
}
