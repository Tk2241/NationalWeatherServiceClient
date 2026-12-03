using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Aviation;

namespace Tk.NationalWeatherService.WebService;

public sealed partial class NationalWeatherServiceApiClient
{
    public Task<NwsHttpResponse<CenterWeatherAdvisoryCollectionGeoJson>> GetCenterWeatherAdvisoriesFromCwsu(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<CenterWeatherAdvisoryGeoJson>> GetCenterWeatherAdvisoryFeomCwsu(CenterWeatherAdvisoryQueryParameters requestData, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<Office>> GetCenterWeatherServiceUnitMetadata(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetGeoJson>> GetSigmet(string atsu, DateOnly date, TimeOnly time, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(SigmetsQueryParameters requestData, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(string atsu, DateOnly date, CancellationToken token)
    {
        throw new NotImplementedException();
    }

}
