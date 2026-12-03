using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Aviation;

[JsonConverter(typeof(JsonStringEnumConverter<CenterWeatherServiceUnitIdValues>))]
public enum CenterWeatherServiceUnitIdValues
{
    ZAB,
    ZAN,
    ZAU,
    ZBW,
    ZDC,
    ZDV,
    ZFA,
    ZFW,
    ZHU,
    ZID,
    ZJX,
    ZKC,
    ZLA,
    ZLC,
    ZMA,
    ZME,
    ZMP,
    ZNY,
    ZOA,
    ZOB,
    ZSE,
    ZTL
}
