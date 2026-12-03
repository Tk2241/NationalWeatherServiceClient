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
}
