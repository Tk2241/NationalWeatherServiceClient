using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Converters;

public sealed class LowerSnakeCaseEnumStringConverter<TEnum> : JsonStringEnumConverter<TEnum>
    where TEnum : struct, Enum
{
    public LowerSnakeCaseEnumStringConverter() : base(JsonNamingPolicy.SnakeCaseLower)
    {
        
    }
}
