using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertScope>))]
public enum AlertScope
{
    Public,
    Restricted,
    Private
}
