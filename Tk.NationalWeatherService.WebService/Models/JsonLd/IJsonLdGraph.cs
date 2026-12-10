namespace Tk.NationalWeatherService.WebService.Models.JsonLd;

public interface IJsonLdGraph<T>
    where T : class
{
    public T Graph { get; }
}
