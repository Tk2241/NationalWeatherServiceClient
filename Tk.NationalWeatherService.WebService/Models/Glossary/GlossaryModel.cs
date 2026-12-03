using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.JsonLd;

namespace Tk.NationalWeatherService.WebService.Models.Glossary;

public sealed class GlossaryModel : IJsonLdContext
{
    [JsonPropertyName(JsonLdPropertyNames.Context)]
    public ContextValue Context { get; init; }
    public  required IReadOnlyList<GlossaryItem> Glossary { get; init; }
}
