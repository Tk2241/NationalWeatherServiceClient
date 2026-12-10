namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public class QuantitativeValueLayer<TQuantitativeValue>
{
    public required IReadOnlyList<TQuantitativeValue> Values { get; init; }
}
