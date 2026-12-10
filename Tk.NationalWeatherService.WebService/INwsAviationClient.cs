using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Aviation;

namespace Tk.NationalWeatherService.WebService;

public interface INwsAviationClient
{
    public Task<NwsHttpResponse<Office>> GetCenterWeatherServiceUnitMetadata(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token = default);
    public Task<NwsHttpResponse<CenterWeatherAdvisoryCollectionGeoJson>> GetCenterWeatherAdvisoriesFromCwsu(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token = default);
    public Task<NwsHttpResponse<CenterWeatherAdvisoryGeoJson>> GetCenterWeatherAdvisoryFeomCwsu(CenterWeatherAdvisoryQueryParameters requestData, CancellationToken token = default);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(SigmetsQueryParameters requestData, CancellationToken token = default);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, CancellationToken token = default);
    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, DateOnly date, CancellationToken token = default);
    public Task<NwsHttpResponse<SigmetGeoJson>> GetSigmet(string atsu, DateOnly date, TimeOnly time, CancellationToken token = default);
}
