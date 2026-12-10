using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;

namespace Tk.NationalWeatherService.WebService;

public interface INwsGridpointClient
{
    public Task<NwsHttpResponse<GridpointGeoJson>> GetGridpointNumericalForecastData(WeatherForcastOfficeIdValues wfo, int gridX, int gridY, CancellationToken token = default);
    public Task<NwsHttpResponse<Gridpoint12hForecastGeoJson>> GetGridpointForecast(WeatherForcastOfficeIdValues wfo, int gridX, int gridY, GridpointForecastUnits units = GridpointForecastUnits.us, CancellationToken token = default);
}
