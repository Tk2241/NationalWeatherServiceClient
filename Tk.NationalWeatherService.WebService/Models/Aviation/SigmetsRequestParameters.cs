namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class SigmetsRequestParameters
{
    public DateTimeOffset? Start { get; init; }
    public DateTimeOffset? End { get; init; }
    public DateOnly? Date { get; init; }
    public string? Atsu { get; init; }
    public string? Sequence { get; init; }
}
