namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class GeoCode
{
    /// <summary>
    /// A list of NWS public zone or county identifiers.
    /// </summary>
    public string[] UGC { get; set; } = [];

    /// <summary>
    /// A list of SAME (Specific Area Message Encoding) codes for affected counties.
    /// </summary>
    public string[] SAME { get; set; } = [];
}
