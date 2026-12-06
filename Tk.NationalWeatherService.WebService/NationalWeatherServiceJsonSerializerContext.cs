using System.Text.Json.Serialization;
using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Alerts;
using Tk.NationalWeatherService.WebService.Models.Aviation;
using Tk.NationalWeatherService.WebService.Models.Glossary;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;

namespace Tk.NationalWeatherService.WebService;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(NwsProblemDetails))]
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
[JsonSerializable(typeof(GlossaryModel))]
[JsonSerializable(typeof(GridpointGeoJson))]
[JsonSerializable(typeof(GridpointQuantitativeValueLayer))]
public sealed partial class NationalWeatherServiceJsonSerializerContext : JsonSerializerContext;
