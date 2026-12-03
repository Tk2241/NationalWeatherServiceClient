namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public closed class AlertRequestParametersBase
{
    public IReadOnlyList<AlertStatus> Status { get; init; } = [];
    public IReadOnlyList<AlertRequestMessageType> MessageType { get; init; } = [];

    /// <summary>
    /// Event name
    /// </summary>
    public IReadOnlyList<string> Event { get; init; } = [];

    /// <summary>
    /// Event code
    /// </summary>
    public IReadOnlyList<string> Code { get; init; } = [];

    /// <summary>
    /// State/territory code or marine area code This parameter is incompatible with the following parameters: point, region, region_type, zone
    /// </summary>
    public IReadOnlyList<AreaCode> Area { get; init; } = [];

    /// <summary>
    /// Point (latitude,longitude) This parameter is incompatible with the following parameters: area, region, region_type, zone
    /// </summary>
    public string? Point { get; init; }

    /// <summary>
    /// Marine region code This parameter is incompatible with the following parameters: area, point, region_type, zone
    /// </summary>
    public IReadOnlyList<MarineRegionCode> Region { get; init; } = [];
    /// <summary>
    /// Region type (land or marine) This parameter is incompatible with the following parameters: area, point, region, zone
    /// </summary>
    public RegionTypes? RegionType { get; init; }

    /// <summary>
    /// Zone ID (forecast or county) This parameter is incompatible with the following parameters: area, point, region, region_type
    /// </summary>
    public IReadOnlyList<string> Zone { get; init; } = [];
    public IReadOnlyList<AlertUrgency> Urgency { get; init; } = [];
    public IReadOnlyList<AlertSeverity> Severity { get; init; } = [];
    public IReadOnlyList<AlertCertainty> Certainty { get; init; } = [];

}
