namespace Tk.NationalWeatherService.WebService.Models.Aviation;

public sealed class CenterWeatherAdvisoryRequestParameters
{
    public CenterWeatherServiceUnitIdValues CwsuId { get; init; }
    public DateOnly Date { get; init; }

    /// <summary>
    /// Sequence number
    /// </summary>
    public int Sequence { get; init; }
}
