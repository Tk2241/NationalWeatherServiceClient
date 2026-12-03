using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

[JsonConverter(typeof(JsonStringEnumConverter<RegionTypes>))]
public enum RegionTypes
{
    [JsonStringEnumMemberName("land")]
    Land,
    [JsonStringEnumMemberName("marine")]
    Marine
}
