using Smart_Station_REST.Models;
using System.Text.Json;

namespace Smart_Station_REST.Services
{
    public class WeatherForecastService : IConsumeRESTService<WeatherAPIResponse>
    {
        private IHttpClientFactory _clientFactory;
        private readonly string APILink = "https://api.open-meteo.com/v1/forecast";

        public WeatherForecastService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<WeatherAPIResponse> Get(string APIQuery = null)
        {
            var httpClient = _clientFactory.CreateClient();

            string APILinkAssembled = APILink + "?" + APIQuery ?? "";

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, APILinkAssembled);

            var httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

            httpResponseMessage.EnsureSuccessStatusCode();
            return JsonSerializer.Deserialize<WeatherAPIResponse>(await httpResponseMessage.Content.ReadAsStringAsync());
        }
    }
}
