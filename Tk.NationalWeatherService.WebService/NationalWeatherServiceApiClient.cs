using System.Net.Http.Headers;
using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Alerts;
using Tk.NationalWeatherService.WebService.Models.Aviation;
using Tk.NationalWeatherService.WebService.Models.Glossary;

namespace Tk.NationalWeatherService.WebService;

public sealed class NationalWeatherServiceApiClient : INationalWeatherServiceApiClient
{
    private readonly HttpClient _httpClient;
    private readonly NationalWeatherServiceJsonSerializerContext _context;

    public NationalWeatherServiceApiClient(IReadOnlyList<ProductInfoHeaderValue> userAgent)
        : this(new HttpClient())
    {
        foreach (ProductInfoHeaderValue productInfo in userAgent)
        {
            _httpClient.DefaultRequestHeaders.UserAgent.Add(productInfo);
        }
    }

    public NationalWeatherServiceApiClient(HttpClient httpClient)
    {
        httpClient.BaseAddress = new Uri("https://api.weather.gov");
        _httpClient = httpClient;
        _context = NationalWeatherServiceJsonSerializerContext.Default;
    }

    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlerts(ActiveAlertRequestParameters request, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<ActiveAlertCount>> GetActiveAlertsCount(CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForArea(string areaId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForRegion(string regionId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForZone(string zoneId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<AlertGeoJson>> GetAlert(string alertId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<AlertCollectionGeoJson>> GetAlerts(AlertRequestParameters request, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<Events>> GetAlertTypes(CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<CenterWeatherAdvisoryCollectionGeoJson>> GetCenterWeatherAdvisoriesFromCwsu(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<CenterWeatherAdvisoryGeoJson>> GetCenterWeatherAdvisoryFeomCwsu(CenterWeatherAdvisoryRequestParameters requestData, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<Office>> GetCenterWeatherServiceUnitMetadata(CenterWeatherServiceUnitIdValues cwsuId, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<GlossaryModel>> GetGlossaryTerms(CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetGeoJson>> GetSigmet(string atsu, DateOnly date, TimeOnly time, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<SigmetCollectionGeoJson>> GetSigmets(SigmetsRequestParameters requestData, CancellationToken token)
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
