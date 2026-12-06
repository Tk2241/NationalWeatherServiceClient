using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models;

namespace Tk.NationalWeatherService.WebService.Converters;

public sealed class StartEndTimeIntervalConverter : JsonConverter<StartEndTimeInterval>
{
    public override StartEndTimeInterval Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected {JsonTokenType.String}, got {reader.TokenType} instead.");
        }

        ReadOnlySpan<char> interval = reader.GetString().AsSpan();

        if (interval.Length == 0)
        {
            throw new JsonException("Interval should not be null.");
        }

        Span<Range> ranges = stackalloc Range[2];
        interval.Split(ranges, '/');

        ReadOnlySpan<char> start = interval[ranges[0]];
        DateTimeOffset startTime = start == "NOW" ? DateTimeOffset.UtcNow : DateTimeOffset.Parse(start, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        
        ReadOnlySpan<char> end = interval[ranges[1]];
        DateTimeOffset endTime = end == "NOW" ? DateTimeOffset.UtcNow : DateTimeOffset.Parse(end, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

        return new StartEndTimeInterval(startTime, endTime);
    }

    public override void Write(Utf8JsonWriter writer, StartEndTimeInterval value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
