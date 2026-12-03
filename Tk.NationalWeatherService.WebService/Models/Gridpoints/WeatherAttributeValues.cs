using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Converters;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<WeatherAttributeValues>))]
public enum WeatherAttributeValues
{
    DamagingWind,
    DryThunderstorms,
    Flooding,
    GustyWind,
    HeavyRain,
    LargeHail,
    SmallHail,
    Tornadoes
}
