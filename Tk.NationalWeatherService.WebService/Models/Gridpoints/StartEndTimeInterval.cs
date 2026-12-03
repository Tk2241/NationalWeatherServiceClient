namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public readonly struct StartEndTimeInterval
{
    public StartEndTimeInterval(DateTimeOffset start, DateTimeOffset end)
    {
        StartTime = start;
        EndTime = end;
    }

    public DateTimeOffset StartTime { get; }
    public DateTimeOffset EndTime { get; }
}
