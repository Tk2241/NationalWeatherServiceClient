namespace Tk.NationalWeatherService.WebService;

public interface INwsApiClient : 
    INwsAlertsClient, 
    INwsAviationClient, 
    INwsGlossaryClient,
    INwsGridpointClient,
    INwsStationsClient,
    INwsOfficesClient,
    INwsPointsClient,
    INwsRadarClient,
    INwsRadioClient,
    INwsProductsClient,
    INwsZonesClient;
