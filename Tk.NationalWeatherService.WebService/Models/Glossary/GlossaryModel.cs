using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Glossary;

public sealed class GlossaryModel
{
    [JsonPropertyName("@context")]
    public ContextValue Context { get; init; }
    public  required IReadOnlyList<GlossaryItem> Glossary { get; init; }
}
