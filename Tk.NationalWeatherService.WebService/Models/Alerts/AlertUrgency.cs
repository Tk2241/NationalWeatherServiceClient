using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertCertainty>))]
public enum AlertUrgency
{
    Immediate,
    Expected,
    Future,
    Past,
    Unknown
}
