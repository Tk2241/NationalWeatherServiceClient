using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

public sealed class AlertReference : IJsonLdId
{
    /// <summary>
    /// An API link to the prior alert.
    /// </summary>
    [JsonPropertyName(JsonLdPropertyNames.Id)]
    public required Uri Id { get; init; }

    /// <summary>
    /// The identifier of the alert message.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The sender of the prior alert.
    /// </summary>
    public required string Sender { get; init; }

    /// <summary>
    /// The time the prior alert was sent.
    /// </summary>
    public DateTimeOffset Sent { get; init; }
}
