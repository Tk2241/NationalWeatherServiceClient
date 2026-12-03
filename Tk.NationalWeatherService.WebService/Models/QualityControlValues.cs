using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models;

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
