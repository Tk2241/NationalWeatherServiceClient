using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Alerts;

namespace Tk.NationalWeatherService.WebService;

public interface INationalWeatherServiceAlertsClient
{
    public Task<NwsHttpResponse<AlertCollectionGeoJson>> GetAlerts(AlertRequestParameters request, CancellationToken token);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlerts(ActiveAlertRequestParameters request, CancellationToken token);
    public Task<NwsHttpResponse<ActiveAlertCount>> GetActiveAlertsCount(CancellationToken token);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForZone(string zoneId, CancellationToken token);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForArea(string areaId, CancellationToken token);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForRegion(string regionId, CancellationToken token);
    public Task<NwsHttpResponse<AlertGeoJson>> GetAlert(string alertId, CancellationToken token);
    public Task<NwsHttpResponse<Events>> GetAlertTypes(CancellationToken token);
}
