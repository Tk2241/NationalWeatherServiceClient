using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Converters;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<TemperatureTrendValues>))]
public enum TemperatureTrendValues
{
    Rising,
    Falling
}
