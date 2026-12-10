namespace Tk.NationalWeatherService.WebService.Models.JsonLd;

public interface IJsonLdGraph<T>
{
    public T Graph { get; }
}
