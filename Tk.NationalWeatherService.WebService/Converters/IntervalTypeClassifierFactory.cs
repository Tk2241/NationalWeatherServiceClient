using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Tk.NationalWeatherService.WebService.Models;

namespace Tk.NationalWeatherService.WebService.Converters;

internal sealed partial class IntervalTypeClassifierFactory : JsonTypeClassifierFactory<Iso8601Interval>
{
    public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
    {
        return (ref reader) =>
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expected {JsonTokenType.String}, got {reader.TokenType} instead.");
            }
            
            string interval = reader.GetString()
                ?? throw new JsonException("Interval returned null.");

            Type? classifiedType = null;
            if (CreateStartEndTimeRegex().IsMatch(interval))
            {
                classifiedType = typeof(StartEndTimeInterval);
            }
            else if (CreateStartTimeDurationRegex().IsMatch(interval))
            {
                classifiedType = typeof(StartTimeDurationInterval);
            }
            else if (CreateDurationEndTimeRegex().IsMatch(interval))
            {
                classifiedType = typeof(DurationEndTimeInterval);
            }

            return classifiedType;
        };
    }

    [GeneratedRegex(@"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(Z|[+-]\d{2}:?\d{2}?)|NOW)\/(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(Z|[+-]\d{2}:?\d{2}?)|NOW)$", RegexOptions.ECMAScript)]
    private static partial Regex CreateStartEndTimeRegex();

    [GeneratedRegex(@"^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(Z|[+-]\d{2}:?\d{2}?)|NOW)\/P(\d+Y)?(\d+M)?(\d+D)?(T(\d+H)?(\d+M)?(\d+S)?)?$", RegexOptions.ECMAScript)]
    private static partial Regex CreateStartTimeDurationRegex();

    [GeneratedRegex(@"^P(\d+Y)?(\d+M)?(\d+D)?(T(\d+H)?(\d+M)?(\d+S)?)?\/(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(Z|[+-]\d{2}:?\d{2}?)|NOW)$", RegexOptions.ECMAScript)]
    private static partial Regex CreateDurationEndTimeRegex();
}
