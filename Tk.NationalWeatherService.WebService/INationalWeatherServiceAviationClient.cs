using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Aviation;

namespace Tk.NationalWeatherService.WebService;

public interface INationalWeatherServiceAviationClient
{
    public Task<NwsHttpResponse<Office>> GetCenterWeatherServiceUnitMetadata(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token);
    public Task<NwsHttpResponse<CenterWeatherAdvisoryCollectionGeoJson>> GetCenterWeatherAdvisoriesFromCwsu(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token);
    public Task<NwsHttpResponse<CenterWeatherAdvisoryGeoJson>> GetCenterWeatherAdvisoryFeomCwsu(CenterWeatherAdvisoryRequestParameters requestData, CancellationToken token);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(SigmetsRequestParameters requestData, CancellationToken token);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, CancellationToken token);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, DateOnly date, CancellationToken token);
    public Task<NwsHttpResponse<SigmetGeoJson>> GetSigmet(string atsu, DateOnly date, TimeOnly time, CancellationToken token);
}
