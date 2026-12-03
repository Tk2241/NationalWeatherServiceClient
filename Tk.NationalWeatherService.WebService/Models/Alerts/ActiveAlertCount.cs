using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

/// <summary>
/// A data structure showing the counts of active alerts broken down by various categories
/// </summary>
public sealed class ActiveAlertCount
{
    /// <summary>
    /// The total number of active alerts
    /// </summary>
    public int Total { get; init; } = 0;

    /// <summary>
    /// The total number of active alerts affecting land zones
    /// </summary>
    public int Land { get; init; } = 0;

    /// <summary>
    /// The total number of active alerts affecting marine zones
    /// </summary>
    public int Marine { get; init; } = 0;

    /// <summary>
    /// Active alerts by marine region
    /// </summary>
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IReadOnlyDictionary<string, int> Regions { get; } = new Dictionary<string, int>();

    /// <summary>
    /// Active alerts by area (state/territory)
    /// </summary>
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IReadOnlyDictionary<string, int> Areas { get; } = new Dictionary<string, int>();

    /// <summary>
    /// Active alerts by NWS public zone or county code
    /// </summary>
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IReadOnlyDictionary<string, int> Zones { get; } = new Dictionary<string, int>();
}
