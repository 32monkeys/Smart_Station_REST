using Smart_Station_REST.Data;
using Smart_Station_REST.Models;
using Microsoft.EntityFrameworkCore;

namespace Smart_Station_REST.Repositories
{
    public class JourneyDbRepo : IRepository<Journey>
    {
        private readonly SmartStationDbContext _context;
        public JourneyDbRepo(SmartStationDbContext context)
        {
            _context = context;
        }

        public async Task<Journey> AddAsync(Journey obj)
        {
            var destination = (obj.Destination ?? string.Empty).Trim();

            var alreadyExists = await _context.Journeys.AnyAsync(j =>
                j.ArrivalTime == obj.ArrivalTime &&
                j.PrepMinutes == obj.PrepMinutes &&
                j.Destination.ToLower() == destination.ToLower());

            if (alreadyExists)
            {
                throw new InvalidOperationException("This journey already exists.");
            }

            var sameDateExists = await _context.Journeys.AnyAsync(j =>
                j.ArrivalTime.Date == obj.ArrivalTime.Date);

            if (sameDateExists)
            {
                throw new InvalidOperationException("A journey already exists for this date.");
            }

            obj.Destination = destination;

            await _context.Journeys.AddAsync(obj);
            await _context.SaveChangesAsync();

            return obj;
        }

        public async Task<Journey> DeleteAsync(int id)
        {
            var journey = _context.Journeys.FirstOrDefault(j => j.Id == id);
            if (journey == null)
            {
                throw new KeyNotFoundException($"Journey with id {id} not found");
            }
            _context.Journeys.Remove(journey);
            await _context.SaveChangesAsync();
            return journey;
        }


        public Task<IEnumerable<Journey>> GetAllAsync(DateTimeOffset? startDate = null, DateTimeOffset? endDate = null)
        {
            var journeys = _context.Journeys.AsQueryable();
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                throw new ArgumentException("Start date cannot be later than end date.");
            }
            if (startDate.HasValue)
            {
                journeys = journeys.Where(j => j.AlarmTime >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                journeys = journeys.Where(j => j.AlarmTime <= endDate.Value);
            }
            return Task.FromResult<IEnumerable<Journey>>(journeys.ToList());
        }

        public Task<Journey> GetByIdAsync(int id)
        {
            var journey = _context.Journeys.FirstOrDefault(j => j.Id == id);
            if (journey == null)
            {
                throw new KeyNotFoundException($"Journey with id {id} not found");
            }
            return Task.FromResult(journey);
        }

        public Task<Journey> UpdateAsync(Journey obj)
        {
            var existingJourney = _context.Journeys.FirstOrDefault(j => j.Id == obj.Id);
            if (existingJourney == null)
            {
                throw new KeyNotFoundException($"Journey with id {obj.Id} not found");
            }
            existingJourney.ArrivalTime = obj.ArrivalTime;
            existingJourney.StartLocation = obj.StartLocation;
            existingJourney.Destination = obj.Destination;
            existingJourney.PrepMinutes = obj.PrepMinutes;
            existingJourney.JourneyMinutes = obj.JourneyMinutes;
            existingJourney.AlarmActive = obj.AlarmActive;
            existingJourney.AlarmTime = obj.AlarmTime;
            _context.SaveChanges();
            return Task.FromResult(existingJourney);

        }
    }
}
