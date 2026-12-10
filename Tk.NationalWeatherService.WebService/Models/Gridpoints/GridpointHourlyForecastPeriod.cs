namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class GridpointHourlyForecastPeriod : ForecastPeriod
{
    public required QuantitativeValue Dewpoint { get; init; }
    public required QuantitativeValue RelativeHumidity { get; init; }
}
