using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Converters;

public sealed class TimeZoneJsonConverter : JsonConverter<TimeZoneInfo>
{
    public override TimeZoneInfo? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        try
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expecting {JsonTokenType.String}, Got {reader.TokenType} instead.");
            }

            string id = reader.GetString() ?? throw new JsonException("timezone string is null.");
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException ex)
        {
            throw new JsonException(null, ex);
        }
        catch (InvalidTimeZoneException ex)
        {
            throw new JsonException(null, ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, TimeZoneInfo value, JsonSerializerOptions options)
    {
        if (value.HasIanaId)
        {
            writer.WriteStringValue(value.Id);
            return;
        }
        
        if (!TimeZoneInfo.TryConvertWindowsIdToIanaId(value.Id, out string? ianaId))
        {
            throw new JsonException("The timezone identifier could not be converted to an iana timezone identifier.");
        }

        writer.WriteStringValue(ianaId);
    }
}
