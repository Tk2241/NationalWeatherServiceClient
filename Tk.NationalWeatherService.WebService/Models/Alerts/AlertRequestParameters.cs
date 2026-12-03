namespace Tk.NationalWeatherService.WebService.Models.Alerts;

/// <summary>
/// Represents values to be sent to the NWS api.
/// </summary>
public sealed class AlertRequestParameters : AlertRequestParametersBase
{
    public DateTimeOffset? Start { get; init; }
    public DateTimeOffset? End { get; init; }
    public int Limit { get; init; } = 500;

    /// <summary>
    /// Pagination cursor
    /// </summary>
    public string? Cursor { get; set; }
}

