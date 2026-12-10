using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smart_Station_REST.Models;
using Smart_Station_REST.Services;
using System.Globalization;

namespace Smart_Station_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IConsumeRESTService<WeatherAPIResponse> _weatherService;
        private readonly IConsumeRESTService<CoordsAPIResponse> _coordService;

        public WeatherController(IConsumeRESTService<WeatherAPIResponse> weatherService, IConsumeRESTService<CoordsAPIResponse> coordService)
        {
            _weatherService = weatherService;
            _coordService = coordService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<WeatherAPIResponse>> Get([FromQuery]string city)
        {
            string coordQuery = $"name={city}&count=5&language=en&format=json";

            CoordsAPIResponse coordResult = await _coordService.Get(coordQuery);
            CoordResult specificCoords = coordResult.Results.FirstOrDefault();
                
            string weatherQuery = $"latitude={specificCoords.Latitude.ToString(CultureInfo.InvariantCulture)}&longitude={specificCoords.Longitude.ToString(CultureInfo.InvariantCulture)}&hourly=weather_code&timezone={specificCoords.Timezone}&past_days=3";
            WeatherAPIResponse weatherResult = await _weatherService.Get(weatherQuery);
            weatherResult.CityName = city;

            return Ok(weatherResult);
        }
    }
}
