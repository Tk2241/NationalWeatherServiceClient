using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Aviation;

namespace Tk.NationalWeatherService.WebService;

public interface INationalWeatherServiceAviationClient
{
    public Task<NwsHttpResponse<Office>> GetCenterWeatherServiceUnitMetadata(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token);
}
