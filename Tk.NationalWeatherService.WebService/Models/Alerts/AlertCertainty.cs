using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertCertainty>))]
public enum AlertCertainty
{
    Observed,
    Likely,
    Possible,
    Unlikely,
    Unknown
}
