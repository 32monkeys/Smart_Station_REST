using Microsoft.AspNetCore.Mvc;
using Smart_Station_REST.Models;
using Smart_Station_REST.Repositories;
using System.Globalization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Smart_Station_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JourneysController : ControllerBase
    {

        private readonly IRepository<Journey> _journeyRepository;

        public JourneysController(IRepository<Journey> journeyRepository)
        {
            _journeyRepository = journeyRepository;
        }


        // GET: api/<JourneysController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<Journey>>> Get([FromQuery] DateTimeOffset? startDate, [FromQuery] DateTimeOffset? endDate)
        {
            try
            {
                IEnumerable<Journey> result = await _journeyRepository.GetAllAsync(startDate: startDate, endDate: endDate);
                if (result == null || result.Count() == 0)
                {
                    return NoContent();
                }
                return Ok(result);
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
        }

        // GET api/<JourneysController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Journey>> Get(int id)
        {
            try
            {
                var journey = await _journeyRepository.GetByIdAsync(id);
                return Ok(journey);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET api/<JourneysController>/by-date/2026-12-01
        [HttpGet("by-date/{date}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Journey>> GetByDate(string date)
        {
            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                return BadRequest("Date must use yyyy-MM-dd format.");
            }

            var journeys = await _journeyRepository.GetAllAsync(null, null);
            var journey = journeys.FirstOrDefault(j => DateOnly.FromDateTime(j.ArrivalTime.DateTime) == parsedDate);
            if (journey == null)
            {
                return NotFound();
            }

            return Ok(journey);
        }

        // POST api/<JourneysController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Journey>> Post(JourneyApiInput value)
        {
            if (string.IsNullOrWhiteSpace(value.Destination))
            {
                return BadRequest("Destination is required.");
            }

            try
            {
                var journey = new Journey
                {
                    ArrivalTime = value.ArrivalTime!.Value,
                    StartLocation = value.StartLocation.Trim(),
                    Destination = value.Destination.Trim(),
                    PrepMinutes = value.PrepMinutes,
                    JourneyMinutes = value.JourneyMinutes,
                    AlarmActive = value.AlarmActive,
                    AlarmTime = value.AlarmTime
                };
                Console.WriteLine(journey);
                var createdJourney = await _journeyRepository.AddAsync(journey);
                return CreatedAtAction(nameof(Get), new { id = createdJourney.Id }, createdJourney);
            }
            catch (InvalidOperationException e)
            {
                return Conflict(e.Message);
            }
        }

        // PUT api/<JourneysController>/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Journey>> Put(int id, JourneyApiInput value)
        {
            if (string.IsNullOrWhiteSpace(value.Destination))
            {
                return BadRequest("Destination is required.");
            }

            try
            {
                var updatedJourney = await _journeyRepository.UpdateAsync(new Journey
                {
                    Id = id,
                    ArrivalTime = value.ArrivalTime!.Value,
                    StartLocation = value.StartLocation.Trim(),
                    Destination = value.Destination.Trim(),
                    PrepMinutes = value.PrepMinutes,
                    JourneyMinutes = value.JourneyMinutes,
                    AlarmActive = value.AlarmActive,
                    AlarmTime = value.AlarmTime
                });

                return Ok(updatedJourney);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException e)
            {
                return Conflict(e.Message);
            }
        }

        // DELETE api/<JourneysController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _journeyRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
