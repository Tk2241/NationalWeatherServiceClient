using System.Text.Json.Serialization;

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
