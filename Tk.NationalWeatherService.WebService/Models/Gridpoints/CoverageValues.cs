using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Converters;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

[JsonConverter(typeof(LowerSnakeCaseEnumStringConverter<CoverageValues>))]
public enum CoverageValues
{
    Areas,
    Brief,
    Chance,
    Definite,
    Few,
    Frequent,
    Intermittent,
    Isolated,
    Likely,
    Numerous,
    Occasional,
    Patchy,
    Periods,
    Scattered,
    SlightChance,
    Widespread
}
