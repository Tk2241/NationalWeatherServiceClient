namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class Events
{
    public Events(IReadOnlyList<string> eventTypes)
    {
        EventTypes = eventTypes;
    }

    public IReadOnlyList<string> EventTypes { get; }
}
