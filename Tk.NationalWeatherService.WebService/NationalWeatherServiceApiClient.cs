using System.Net.Http.Headers;
using System.Text.Json;

namespace Tk.NationalWeatherService.WebService;

public sealed class NationalWeatherServiceApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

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
    }
}
