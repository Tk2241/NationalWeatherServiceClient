namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class ExpectedWeatherPhenomenon
{
    public CoverageValues Coverage { get; init; }
    public WeatherValues Weather { get; init; }
    public IntensityValues Intensity { get; init; }
    public required QuantitativeValue Visibility { get; init; }
    public WeatherAttributeValues Attributes { get; init; }
}
