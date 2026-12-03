using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertMessageType>))]
public enum AlertMessageType
{
    Alert,
    Update,
    Cancel,
    Ack,
    Error
}
