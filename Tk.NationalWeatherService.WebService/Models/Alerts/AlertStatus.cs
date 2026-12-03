using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<AlertStatus>))]
public enum AlertStatus
{
    Actual,
    Exercise,
    System,
    Test,
    Draft
}
