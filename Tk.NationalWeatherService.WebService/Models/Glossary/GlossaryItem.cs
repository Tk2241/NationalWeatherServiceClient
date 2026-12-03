namespace Tk.NationalWeatherService.WebService.Models.Glossary;

public sealed class GlossaryItem
{
    public required string Term { get; init; }
    public required string Definition { get; init; }
}
