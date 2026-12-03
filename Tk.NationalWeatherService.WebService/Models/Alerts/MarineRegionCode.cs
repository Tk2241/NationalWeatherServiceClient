using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<MarineRegionCode>))]
public enum MarineRegionCode
{
    AL,
    AT,
    GL,
    GM,
    PA,
    PI
}
