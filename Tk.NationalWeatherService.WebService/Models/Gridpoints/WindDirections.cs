using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Gridpoints;

public enum WindDirectionValues
{
    [JsonStringEnumMemberName("")] NoDirection,
    [JsonStringEnumMemberName("N")] North,
    [JsonStringEnumMemberName("NNE")] NorthNorthEast,
    [JsonStringEnumMemberName("NE")] NorthEast,
    [JsonStringEnumMemberName("ENE")] EastNorthEast,
    [JsonStringEnumMemberName("E")] East,
    [JsonStringEnumMemberName("ESE")] EastSouthEast,
    [JsonStringEnumMemberName("SE")] SouthEast,
    [JsonStringEnumMemberName("SSE")] SouthSouthEast,
    [JsonStringEnumMemberName("S")] South,
    [JsonStringEnumMemberName("SSW")] SouthSouthWest,
    [JsonStringEnumMemberName("SW")] SouthWest,
    [JsonStringEnumMemberName("WSW")] WestSouthWest,
    [JsonStringEnumMemberName("W")] West,
    [JsonStringEnumMemberName("WNW")] WestNorthWest,
    [JsonStringEnumMemberName("NW")] NorthWest,
    [JsonStringEnumMemberName("NNW")] NorthNorthWest
}
