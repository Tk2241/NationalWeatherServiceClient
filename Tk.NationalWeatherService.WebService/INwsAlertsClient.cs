using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Alerts;

namespace Tk.NationalWeatherService.WebService;

public interface INwsAlertsClient
{
    public Task<NwsHttpResponse<AlertCollectionGeoJson>> GetAlerts(AlertQueryParameters request, CancellationToken token = default);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlerts(ActiveAlertQueryParameters request, CancellationToken token = default);
    public Task<NwsHttpResponse<ActiveAlertCount>> GetActiveAlertsCount(CancellationToken token = default);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForZone(string zoneId, CancellationToken token = default);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForArea(string areaId, CancellationToken token = default);
    public Task<NwsHttpResponse<ActiveAlertCollectionGeoJson>> GetActiveAlertsForRegion(string regionId, CancellationToken token = default);
    public Task<NwsHttpResponse<AlertGeoJson>> GetAlert(string alertId, CancellationToken token = default);
    public Task<NwsHttpResponse<Events>> GetAlertTypes(CancellationToken token = default);
}
