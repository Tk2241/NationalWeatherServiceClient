using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(JsonStringEnumConverter<GridpointForecastUnits>))]
public enum GridpointForecastUnits
{
    us,
    si
}
