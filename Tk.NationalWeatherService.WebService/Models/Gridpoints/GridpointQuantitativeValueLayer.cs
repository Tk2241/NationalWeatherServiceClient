using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public sealed class GridpointQuantitativeValueLayer : QuantitativeValueLayer<GridpointQuantitativeValue>
{
    [JsonPropertyName("uom")]
    public required string UnitOfMeasure { get; init; }
}
