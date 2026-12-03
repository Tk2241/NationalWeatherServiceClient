using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models.Alerts;
using Tk.NationalWeatherService.WebService.Models.Aviation;

namespace Tk.NationalWeatherService.WebService;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AlertCollectionGeoJson))]
[JsonSerializable(typeof(ActiveAlertCollectionGeoJson))]
[JsonSerializable(typeof(AlertGeoJson))]
[JsonSerializable(typeof(ActiveAlertCount))]
[JsonSerializable(typeof(Events))]
[JsonSerializable(typeof(Office))]
[JsonSerializable(typeof(CenterWeatherAdvisoryGeoJson))]
[JsonSerializable(typeof(CenterWeatherAdvisoryCollectionGeoJson))]
[JsonSerializable(typeof(SigmetCollectionGeoJson))]
[JsonSerializable(typeof(SigmetGeoJson))]
internal partial class NationalWeatherServiceJsonSerializerContext : JsonSerializerContext;
