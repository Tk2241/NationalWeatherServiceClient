using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using Tk.NationalWeatherService.WebService.Models;

namespace Tk.NationalWeatherService.WebService.Converters;

public sealed class StartTimeDurationIntervalConverter : JsonConverter<StartTimeDurationInterval>
{
    public override StartTimeDurationInterval Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected {JsonTokenType.String}, got {reader.TokenType}.");
        }

        ReadOnlySpan<char> interval = reader.GetString().AsSpan();
        if (interval.Length == 0)
        {
            throw new JsonException("Interval string is null.");
        }

        Span<Range> ranges = stackalloc Range[2];
        interval.Split(ranges, '/');

        ReadOnlySpan<char> start = interval[ranges[0]];
        DateTimeOffset startDate = start == "NOW" ? DateTimeOffset.UtcNow : DateTimeOffset.Parse(start, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        
        TimeSpan duration = XmlConvert.ToTimeSpan(interval[ranges[1]].ToString());
    }

    public override void Write(Utf8JsonWriter writer, StartTimeDurationInterval value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}
