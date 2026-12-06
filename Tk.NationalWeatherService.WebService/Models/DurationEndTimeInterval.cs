using System.Xml;

namespace Tk.NationalWeatherService.WebService.Models;

public readonly struct DurationEndTimeInterval
{
    public DurationEndTimeInterval(TimeSpan duration, DateTimeOffset end)
    {
        Duration = duration;
        EndTime = end;
    }

    public DateTimeOffset EndTime { get; }
    public TimeSpan Duration { get; }

    public override string ToString()
    {
        string duration = XmlConvert.ToString(Duration);
        return $"{Duration}/{EndTime:O}";
    }
}
