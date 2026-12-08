using Smart_Station_REST.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Smart_Station_REST.Services
{
    public class CityCoordinateService : IConsumeRESTService<CoordsAPIResponse>
    {
        private IHttpClientFactory _clientFactory;
        private readonly string APILink = "https://geocoding-api.open-meteo.com/v1/search";

        public CityCoordinateService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<CoordsAPIResponse> Get(string APIQuery = null)
        {
            var httpClient = _clientFactory.CreateClient();

            string APILinkAssembled = APILink + "?" + APIQuery ?? "";

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, APILinkAssembled);

            var httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

            httpResponseMessage.EnsureSuccessStatusCode();
            return JsonSerializer.Deserialize<CoordsAPIResponse>(await httpResponseMessage.Content.ReadAsStringAsync());
        }
    }
}
