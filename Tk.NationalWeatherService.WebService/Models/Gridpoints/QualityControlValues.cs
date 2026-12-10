using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(JsonStringEnumConverter<QualityControlValues>))]
public enum QualityControlValues
{
    Z,
    C,
    S,
    V,
    X,
    Q,
    G,
    B,
    T
}
