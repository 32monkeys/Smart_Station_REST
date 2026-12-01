using Microsoft.AspNetCore.Mvc;
using Smart_Station_REST.Models;
using Smart_Station_REST.Repositories;
using Smart_Station_REST.Services;
using System.Globalization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Smart_Station_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JourneysController : ControllerBase
    {

        private readonly IRepository<Journey> _journeyRepository;
        private readonly IJourneyPlanner _journeyPlanner;

        public JourneysController(
            IRepository<Journey> journeyRepository,
            IJourneyPlanner journeyPlanner)
        {
            _journeyRepository = journeyRepository;
            _journeyPlanner = journeyPlanner;
        }


        // GET: api/<JourneysController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Journey>>> Get()
        {
            var journeys = await _journeyRepository.GetAllAsync();
            return Ok(journeys);
        }

        // GET api/<JourneysController>/5
        [HttpGet("{id:int}")]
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

            var journeys = await _journeyRepository.GetAllAsync();
            var journey = journeys.FirstOrDefault(j => DateOnly.FromDateTime(j.ArrivalTime.DateTime) == parsedDate);
            if (journey == null)
            {
                return NotFound();
            }

            return Ok(journey);
        }

        // POST api/journeys/plan
        [HttpPost("plan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<JourneyPlan>> Plan(JourneyUpsertRequest value)
        {
            var plan = await _journeyPlanner.PlanAsync(value);
            return Ok(plan);
        }

        // POST api/<JourneysController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Journey>> Post(JourneyUpsertRequest value)
        {
            try
            {
                var journey = new Journey
                {
                    ArrivalTime = value.ArrivalTime!.Value,
                    JourneyMinutes = value.JourneyMinutes,
                    PrepMinutes = value.PrepMinutes,
                };
                var createdJourney = await _journeyRepository.AddAsync(journey);
                return CreatedAtAction(nameof(Get), new { id = createdJourney.Id }, createdJourney);
            }
            catch (InvalidOperationException e)
            {
                return Conflict(e.Message);
            }
        }

        // PUT api/<JourneysController>/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Journey>> Put(int id, JourneyUpsertRequest value)
        {
            try
            {
                var updatedJourney = await _journeyRepository.UpdateAsync(new Journey
                {
                    Id = id,
                    ArrivalTime = value.ArrivalTime!.Value,
                    JourneyMinutes = value.JourneyMinutes,
                    PrepMinutes = value.PrepMinutes,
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
        [HttpDelete("{id:int}")]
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
