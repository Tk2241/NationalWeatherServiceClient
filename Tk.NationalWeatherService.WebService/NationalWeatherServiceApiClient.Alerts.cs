using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Alerts;

namespace Tk.NationalWeatherService.WebService;

public sealed partial class NationalWeatherServiceApiClient
{
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlerts(ActiveAlertQueryParameters request, CancellationToken token)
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

    public Task<NwsHttpResponse<AlertCollectionGeoJson>> GetAlerts(AlertQueryParameters request, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<NwsHttpResponse<Events>> GetAlertTypes(CancellationToken token)
    {
        throw new NotImplementedException();
    }

}
