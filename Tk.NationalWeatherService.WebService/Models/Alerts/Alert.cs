using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

/// <summary>
/// An object representing a public alert message. 
/// Unless otherwise noted, the fields in this object correspond to the National Weather Service CAP v1.2 specification, which extends the OASIS Common Alerting Protocol (CAP) v1.2 specification and USA Integrated Public Alert and Warning System (IPAWS) Profile v1.0. 
/// Refer to this documentation for more complete information. 
/// <see href="http://docs.oasis-open.org/emergency/cap/v1.2/CAP-v1.2-os.html"/> 
/// <see href="http://docs.oasis-open.org/emergency/cap/v1.2/ipaws-profile/v1.0/cs01/cap-v1.2-ipaws-profile-cs01.html"/> 
/// <see href="https://vlab.noaa.gov/web/nws-common-alerting-protocol/cap-documentation"/>
/// </summary>
public sealed class Alert
{
    /// <summary>
    /// The identifier of the alert message.
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// A textual description of the area affected by the alert.
    /// </summary>
    [JsonPropertyName("areaDesc")]
    public required string AreaDescription { get; set; }

    /// <summary>
    /// Lists of codes for NWS public zones and counties affected by the alert.
    /// </summary>
    public required GeoCode GeoCode { get; set; }

    /// <summary>
    /// An array of API links for zones affected by the alert. This is an API-specific extension field and is not part of the CAP specification.
    /// </summary>
    public Uri[] AffectedZones { get; set; } = [];

    /// <summary>
    /// A list of prior alerts that this alert updates or replaces.
    /// </summary>
    public AlertReference[] References { get; set; } = [];

    /// <summary>
    /// The time of the origination of the alert message.
    /// </summary>
    public DateTimeOffset Sent { get; set; }

    /// <summary>
    /// The effective time of the information of the alert message.
    /// </summary>
    public DateTimeOffset Effective { get; set; }

    /// <summary>
    /// The expected time of the beginning of the subject event of the alert message.
    /// </summary>
    public DateTimeOffset? Onset { get; set; }

    /// <summary>
    /// The expiry time of the information of the alert message.
    /// </summary>
    public DateTimeOffset Expires { get; set; }

    /// <summary>
    /// The expected end time of the subject event of the alert message.
    /// </summary>
    public DateTimeOffset Ends { get; set; }

    public AlertStatus Status { get; set; }
    public AlertMessageType MessageType { get; set; }

    /// <summary>
    /// The code denoting the category of the subject event of the alert message.
    /// </summary>
    public AlertCategory Category { get; set; }
    public AlertSeverity Severity { get; set; }
    public AlertCertainty Certainty { get; set; }
    public AlertUrgency Urgency { get; set; }

    /// <summary>
    /// The text denoting the type of the subject event of the alert message.
    /// </summary>
    public required string Event { get; set; }

    /// <summary>
    /// Email address of the NWS webmaster.
    /// </summary>
    public required string Sender { get; set; }

    /// <summary>
    /// The text naming the originator of the alert message.
    /// </summary>
    public required string SenderName { get; set; }

    /// <summary>
    /// The text headline of the alert message.
    /// </summary>
    public string? Headline { get; set; }

    /// <summary>
    /// The text describing the subject event of the alert message.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// The text describing the recommended action to be taken by recipients of the alert message.
    /// </summary>
    public string? Instruction { get; set; }

    /// <summary>
    /// The text note accompanying the alert message. Per CAP spec, this should accompany alerts with a status of "Test".
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// The code denoting the type of action recommended for the target audience. This corresponds to responseType in the CAP specification.
    /// </summary>
    public AlertResponse Response { get; set; }

    /// <summary>
    /// System-specific additional parameters associated with the alert message. The keys in this object correspond to parameter definitions in the NWS CAP specification.
    /// </summary>
    public required JsonObject Parameters { get; set; }

    /// <summary>
    /// The code denoting the intended distribution of the alert message.
    /// </summary>
    public AlertScope Scope { get; set; }

    /// <summary>
    /// The code denoting the special handling of the alert message.
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// The code denoting the language of the info sub-element of the alert message.
    /// </summary>
    public required string Language { get; set; }

    /// <summary>
    /// The identifier of the hyperlink associating additional information within the alert message.
    /// </summary>
    public required string Web { get; set; }

    /// <summary>
    /// System-specific code identifiying the event type of the alert message The keys in this object correspond to eventCode definitions in the NWS CAP specification.
    /// </summary>
    public required JsonObject EventCode { get; set; }
}
