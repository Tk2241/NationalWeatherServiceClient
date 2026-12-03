namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class Sigmet
{
    public required Uri Id { get; init; }
    public DateTimeOffset DateIssued { get; init; }
    public string? Fir { get; init; }
    public required string Atsu { get; init; }
    public string? Sequence { get; init; }
    public Uri? Phenomenon { get; init; }
    public DateTimeOffset Start { get; init; }
    public DateTimeOffset End { get; init; }
}
