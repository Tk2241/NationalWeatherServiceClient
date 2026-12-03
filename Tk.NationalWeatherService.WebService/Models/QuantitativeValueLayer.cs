namespace Tk.NationalWeatherService.WebService.Models;

public class QuantitativeValueLayer<TQuantitativeValue>
{
    public required IReadOnlyList<TQuantitativeValue> Values { get; init; }
}
