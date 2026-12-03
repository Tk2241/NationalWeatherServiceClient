using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Converters;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<WeatherValues>))]
public enum WeatherValues
{
    BlowingDust,
    BlowingSand,
    BlowingSnow,
    Drizzle,
    Fog,
    FreezingFog,
    FreezingDrizzle,
    FreezingRain,
    FreezingSpray,
    Frost,
    Hail,
    Haze,
    IceCrystals,
    IceFog,
    Rain,
    RainShowers,
    Sleet,
    Smoke,
    Snow,
    SnowShowers,
    Thunderstorms,
    VolcanicAsh,
    WaterSpouts
}
