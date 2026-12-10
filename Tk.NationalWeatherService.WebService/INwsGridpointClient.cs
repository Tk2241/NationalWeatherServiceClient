using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;

namespace Tk.NationalWeatherService.WebService;

public interface INwsGridpointClient
{
    public Task<NwsHttpResponse<GridpointGeoJson>> GetGridpointNumericalForecastData(WeatherForcastOfficeIdValues wfo, int gridX, int gridY, CancellationToken token);
}
