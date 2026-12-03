using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Converters;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<IntensityValues>))]
public enum IntensityValues
{
    VeryLight,
    Light,
    Moderate,
    Heavy
}
