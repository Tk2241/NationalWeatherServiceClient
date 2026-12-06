using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

namespace Tk.NationalWeatherService.WebService.Models;

public sealed partial record IsoDuration(uint Seconds, uint Minutes, uint Hours, uint Days, uint Months, uint Years) : IParsable<IsoDuration>
{
    public static IsoDuration Parse(string s, IFormatProvider? provider)
    {
        if (!TryParse(s, provider, out IsoDuration? result))
        {
            throw new FormatException("The provided string is invald.");
        }

        return result;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out IsoDuration result)
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        StringBuilder sb = new('P');
        if (Years > 0 || Months > 0 || Days > 0)
        {
            if (Years > 0)
            {
                sb.Append($"{Years}Y");
            }

            if (Months > 0)
            {
                sb.Append($"{Months}M");
            }

            if (Days > 0)
            {
                sb.Append($"{Days}D");
            }
        }

        if (Hours > 0 || Minutes > 0 || Seconds > 0)
        {
            sb.Append('T');

            if (Hours > 0)
            {
                sb.Append($"{Hours}H");
            }

            if (Minutes > 0)
            {
                sb.Append($"{Minutes}M");
            }

            if (Seconds > 0)
            {
                sb.Append($"{Seconds}S");
            }
        }

        if (sb.Length == 1)
        {
            sb.Append("T0S");
        }

        return sb.ToString();
    }
    
    [GeneratedRegex("^P(\\d+Y)?(\\d+M)?(\\d+D)?(T(\\d+H)?(\\d+M)?(\\d+S)?)?$", RegexOptions.ECMAScript)]
    private static partial Regex CreateDurationRegex();
}
