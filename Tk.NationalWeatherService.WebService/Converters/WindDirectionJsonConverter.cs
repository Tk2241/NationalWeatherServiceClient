using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;

namespace Tk.NationalWeatherService.WebService.Converters;

public sealed class WindDirectionJsonConverter : JsonConverter<WindDirectionValues>
{
    public override WindDirectionValues Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("The property value is not a string");
        }

        string value = reader.GetString() ?? throw new JsonException("The propery 'windDirection' does not exist.");

        FieldInfo? enumField = typeToConvert.GetFields()
            .FirstOrDefault(ef =>
            {
                var attribute = ef.GetCustomAttribute<JsonStringEnumMemberNameAttribute>();
                return attribute?.Name == value;
            }) ?? throw new InvalidOperationException("An enum field for the provided value does not exist.");

        return Enum.Parse<WindDirectionValues>(enumField.Name);
    }

    public override void Write(Utf8JsonWriter writer, WindDirectionValues value, JsonSerializerOptions options)
    {
        Type enumType = typeof(WindDirectionValues);

        string? enumName = Enum.GetName(enumType, value);
        if (enumName == null)
        {
            return;
        }

        FieldInfo? info = enumType.GetField(enumName);

        if (info == null)
        {
            return;
        }

        var attribute = info.GetCustomAttribute<JsonStringEnumMemberNameAttribute>();
        if (attribute == null)
        {
            return;
        }

        writer.WriteStringValue(attribute.Name);
    }
}
