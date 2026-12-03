using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Tk.NationalWeatherService.WebService.Models;
using Tk.NationalWeatherService.WebService.Models.Glossary;

namespace Tk.NationalWeatherService.WebService;

public sealed partial class NationalWeatherServiceApiClient : INationalWeatherServiceApiClient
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


    public Task<NwsHttpResponse<GlossaryModel>> GetGlossaryTerms(CancellationToken token)
    {
        throw new NotImplementedException();
    }

    private async Task<NwsHttpResponse<TResponse>> CreateResponse<TResponse>(HttpResponseMessage response, JsonTypeInfo<TResponse> responseTypeInfo, CancellationToken token)
    {
        if (!response.IsSuccessStatusCode)
        {
            if (response.Content.Headers.ContentType?.MediaType == MediaTypeNames.Application.ProblemJson)
            {
                NwsProblemDetails? problemDetails = await response.Content.ReadFromJsonAsync<NwsProblemDetails>(_context.NwsProblemDetails, token);
                return new NwsHttpResponse<TResponse>(problemDetails!, response.Headers);
            }

            response.EnsureSuccessStatusCode();
        }

        TResponse responseBody = await response.Content.ReadFromJsonAsync<TResponse>(responseTypeInfo, token)
            ?? throw new JsonException("success response returned null.");

        return new NwsHttpResponse<TResponse>(responseBody, response.Headers);
    }
}
