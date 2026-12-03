using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Glossary;

namespace Tk.NationalWeatherService.WebService;

public interface INationalWeatherServiceGlossaryClient
{
    public Task<NwsHttpResponse<GlossaryModel>> GetGlossaryTerms(CancellationToken token);
}
