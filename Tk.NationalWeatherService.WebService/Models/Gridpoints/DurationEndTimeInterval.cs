namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public readonly struct DurationEndTimeInterval
{
    public DurationEndTimeInterval(TimeSpan duration, DateTimeOffset end)
    {
        Duration = duration;
        EndTime = end;
    }

    public DateTimeOffset EndTime { get; }
    public TimeSpan Duration { get; }
}
