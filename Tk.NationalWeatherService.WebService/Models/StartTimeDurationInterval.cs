using System.Xml;

namespace Tk.NationalWeatherService.WebService.Models;

public readonly struct StartTimeDurationInterval
{
    public StartTimeDurationInterval(DateTimeOffset start, TimeSpan duration)
    {
        StartTime = start;
        Duration = duration;
    }

    public DateTimeOffset StartTime { get; }
    public TimeSpan Duration { get; }

    public override string ToString()
    {
        string duration = XmlConvert.ToString(Duration);
        return $"{StartTime:O}/{Duration}";
    }
}