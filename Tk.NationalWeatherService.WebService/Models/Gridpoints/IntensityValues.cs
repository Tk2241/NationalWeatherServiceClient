using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<IntensityValues>))]
public enum IntensityValues
{
    VeryLight,
    Light,
    Moderate,
    Heavy
}
