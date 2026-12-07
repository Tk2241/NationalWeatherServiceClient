using System.Net.Http.Headers;

namespace Tk.NationalWeatherService.WebService.Models;

///<summary>A union type representing the response body. Can be either <typeparamref name="TSuccess"/> or <see cref="NwsProblemDetails"/>.</summary>
public readonly union NwsHttpResponseBody<TSuccess>(TSuccess, NwsProblemDetails);

/// <summary>
/// A model that provides the http response content returned by the National Weather Service api.
/// </summary>
/// <typeparam name="TSuccessResponse">The type used for the response body when successful.</typeparam>
public sealed class NwsHttpResponse<TSuccessResponse>
{
    internal NwsHttpResponse(NwsHttpResponseBody<TSuccessResponse> body, HttpResponseHeaders headers)
    {
        Body = body;
        Headers = headers;
    }

    /// <summary>
    /// Contains the response body. Can be either <typeparamref name="TSuccessResponse"/> or <see cref="NwsProblemDetails"/>.
    /// </summary>
    public NwsHttpResponseBody<TSuccessResponse> Body { get; }

    /// <summary>
    /// Provides the headers returned in the http response.
    /// </summary>
    public HttpResponseHeaders Headers { get; }
}