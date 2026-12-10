namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class QuantitativeValue
{
    public double? Value { get; init; }
    public double MaxValue { get; init; }
    public double MinValue { get; init; }
    public required string UnitCode { get; init; }
    public QualityControlValues QualityControl { get; init; }
}
