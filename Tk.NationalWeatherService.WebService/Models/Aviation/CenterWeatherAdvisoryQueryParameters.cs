namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisoryQueryParameters
{
    public CenterWeatherServiceUnitIdValues CwsuId { get; init; }
    public DateOnly Date { get; init; }

    /// <summary>
    /// Sequence number
    /// </summary>
    public int Sequence { get; init; }
}
