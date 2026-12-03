using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class AlertReference
{
    /// <summary>
    /// An API link to the prior alert.
    /// </summary>
    [JsonPropertyName("@id")]
    public required string Id { get; set; }

    /// <summary>
    /// The identifier of the alert message.
    /// </summary>
    public required string Identifier { get; set; }

    /// <summary>
    /// The sender of the prior alert.
    /// </summary>
    public required string Sender { get; set; }

    /// <summary>
    /// The time the prior alert was sent.
    /// </summary>
    public DateTimeOffset Sent { get; set; }
}
