namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public closed class TimeIntervalQuantitativeValueBase<TValue>
{
    public Iso8601Interval ValidTime { get; init; }
    public required TValue Value { get; init; }
}


public sealed class WeatherQuantitativeValues : TimeIntervalQuantitativeValueBase<IReadOnlyList<ExpectedWeatherPhenomenon>>;
public class HazardsQuantitativeValues : TimeIntervalQuantitativeValueBase<IReadOnlyList<ExpectedHazard>>;
