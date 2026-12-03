namespace Tk.NationalWeatherService.WebService;

public interface INationalWeatherServiceApiClient : 
    INationalWeatherServiceAlertsClient, 
    INationalWeatherServiceAviationClient, 
    INationalWeatherServiceGlossaryClient,
    INationalWeatherServiceGridpointClient;
