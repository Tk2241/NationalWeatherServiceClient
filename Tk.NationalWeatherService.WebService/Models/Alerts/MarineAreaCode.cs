using System.Text.Json.Serialization;

namespace Tk.NationalWeatherService.WebService.Models.Alerts;

/// <summary>
/// Marine area code as defined in NWS Directive 10-302:
/// <list type="bullet">
/// <item>AM: Western North Atlantic Ocean and along U.S. East Coast south of Currituck Beach Light NC following the coastline into Gulf of Mexico to Ocean Reef FL including the Caribbean</item>
/// <item>AN: Western North Atlantic Ocean and along U.S. East Coast from Canadian border south to Currituck Beach Light NC</item>
/// <item>GM: Gulf of Mexico and along the U.S. Gulf Coast from the Mexican border to Ocean Reef FL</item>
/// <item>LC: Lake St. Clair</item>
/// <item>LE: Lake Erie</item>
/// <item>LH: Lake Huron</item>
/// <item>LM: Lake Michigan</item>
/// <item>LO: Lake Ontario</item>
/// <item>LS: Lake Superior</item>
/// <item>PH: Central Pacific Ocean including Hawaiian waters</item>
/// <item>PK: North Pacific Ocean near Alaska and along Alaska coastline including the Bering Sea and the Gulf of Alaska</item>
/// <item>PM: Western Pacific Ocean including Mariana Island waters</item>
/// <item>PS: South Central Pacific Ocean including American Samoa waters</item>
/// <item>PZ: Eastern North Pacific Ocean and along U.S. West Coast from Canadian border to Mexican border</item>
/// <item>SL: St. Lawrence River above St. Regis</item>
/// </list>
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<MarineAreaCode>))]
public enum MarineAreaCode
{
    AM,
    AN,
    GM,
    LC,
    LE,
    LH,
    LM,
    LO,
    LS,
    PH,
    PK,
    PM,
    PS,
    PZ,
    SL
}
