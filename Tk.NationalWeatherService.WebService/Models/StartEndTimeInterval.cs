using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Converters;

namespace Tk.NationalWeatherService.WebService.Models;

[JsonConverter(typeof(StartEndTimeIntervalConverter))]
public readonly struct StartEndTimeInterval
{
    public StartEndTimeInterval(DateTimeOffset start, DateTimeOffset end)
    {
        StartTime = start;
        EndTime = end;
    }

    public DateTimeOffset StartTime { get; }
    public DateTimeOffset EndTime { get; }

    public override string ToString()
    {
        return $"{StartTime:O}/{EndTime:O}";
    }
}
