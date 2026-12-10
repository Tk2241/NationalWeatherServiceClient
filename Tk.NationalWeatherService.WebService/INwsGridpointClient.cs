using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;
using Tk.NationalWeatherService.WebService.Models.Stations;

namespace Tk.NationalWeatherService.WebService;

public interface INwsGridpointClient
{
    public Task<NwsHttpResponse<GridpointGeoJson>> GetGridpointNumericalForecastData(
        WeatherForcastOfficeIdValues wfo,
        int gridX,
        int gridY,
        CancellationToken token = default);

    public Task<NwsHttpResponse<Gridpoint12hForecastGeoJson>> GetGridpointForecast(
        WeatherForcastOfficeIdValues wfo,
        int gridX,
        int gridY,
        GridpointForecastUnits units = GridpointForecastUnits.us,
        CancellationToken token = default);

    public Task<NwsHttpResponse<GridpointHourlyForecastGeoJson>> GetGridpointForecastHourly(
        WeatherForcastOfficeIdValues wfo,
        int gridX,
        int gridY,
        GridpointForecastUnits units = GridpointForecastUnits.us,
        CancellationToken token = default);

    public Task<NwsHttpResponse<ObservationStationCollectionGeoJson>> GetGridpointObservationStations(
        WeatherForcastOfficeIdValues wfo,
        int gridX,
        int gridY,
        int limit = 500,
        CancellationToken token = default);
}
