using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertRequestMessageType>))]
public enum AlertRequestMessageType
{
    [JsonStringEnumMemberName("alert")]
    Alert,
    [JsonStringEnumMemberName("update")]
    Update,
    [JsonStringEnumMemberName("cancel")]
    Cancel
}