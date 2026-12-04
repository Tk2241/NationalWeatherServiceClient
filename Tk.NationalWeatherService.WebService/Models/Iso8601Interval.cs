using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Converters;

namespace Tk.NationalWeatherService.WebService.Models;

[JsonUnion(TypeClassifier = typeof(IntervalTypeClassifierFactory))]
[Union]
public readonly struct Iso8601Interval : IUnion
{
    private enum TimeIntervalDiscriminatorValues
    {
        None,
        StartEndTime,
        StartTimeDuration,
        DurationEndTime
    }

    private readonly StartEndTimeInterval _startEndTimeValue;
    private readonly StartTimeDurationInterval _startTimeDurationValue;
    private readonly DurationEndTimeInterval _durationEndTimeValue;
    private readonly TimeIntervalDiscriminatorValues _discriminator;

    public Iso8601Interval(StartEndTimeInterval value)
    {
        _startEndTimeValue = value;
        _discriminator = TimeIntervalDiscriminatorValues.StartEndTime;
    }

    public Iso8601Interval(StartTimeDurationInterval value)
    {
        _startTimeDurationValue = value;
        _discriminator = TimeIntervalDiscriminatorValues.StartTimeDuration;
    }

    public Iso8601Interval(DurationEndTimeInterval value)
    {
        _durationEndTimeValue = value;
        _discriminator = TimeIntervalDiscriminatorValues.DurationEndTime;
    }

    public object? Value => _discriminator switch
    {
        TimeIntervalDiscriminatorValues.StartEndTime => _startEndTimeValue,
        TimeIntervalDiscriminatorValues.StartTimeDuration => _startTimeDurationValue,
        TimeIntervalDiscriminatorValues.DurationEndTime => _durationEndTimeValue,
        _ => null
    };

    public bool HasValue => _discriminator != TimeIntervalDiscriminatorValues.None;

    public bool TryGetValue(out StartEndTimeInterval value)
    {
        bool isValue = _discriminator == TimeIntervalDiscriminatorValues.StartEndTime;
        value = isValue ? _startEndTimeValue : default;
        return isValue;
    }

    public bool TryGetValue(out StartTimeDurationInterval value)
    {
        bool isValue = _discriminator == TimeIntervalDiscriminatorValues.StartTimeDuration;
        value = isValue ? _startTimeDurationValue : default;
        return isValue;
    }

    public bool TryGetValue(out DurationEndTimeInterval value)
    {
        bool isValue = _discriminator == TimeIntervalDiscriminatorValues.DurationEndTime;
        value = isValue ? _durationEndTimeValue : default;
        return isValue;
    }
}
