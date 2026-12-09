using Smart_Station_REST.Models;

namespace Smart_Station_REST.Repositories
{
    public class JourneyRepository : IRepository<Journey>
    {
        private readonly List<Journey> _journeys = new List<Journey>();
        private int _nextId = 1;

        public Task<Journey> AddAsync(Journey obj)
        {
            if (_journeys.Any(j =>
                j.ArrivalTime.EqualsExact(obj.ArrivalTime) &&
                string.Equals(j.Destination, obj.Destination, StringComparison.OrdinalIgnoreCase) &&
                j.PrepMinutes == obj.PrepMinutes))
            {
                throw new InvalidOperationException("This journey already exists.");
            }

            if (_journeys.Any(j => j.ArrivalTime.Date == obj.ArrivalTime.Date))
            {
                throw new InvalidOperationException("A journey already exists for this date.");
            }

            obj.Id = _nextId++;
            _journeys.Add(obj);
            return Task.FromResult(obj);
        }

        public Task<Journey> DeleteAsync(int id)
        {
            var journey = _journeys.FirstOrDefault(j => j.Id == id);
            if (journey == null)
            {
                throw new KeyNotFoundException($"Journey with id {id} not found");
            }

            _journeys.Remove(journey);
            return Task.FromResult(journey);
        }

        public Task<IEnumerable<Journey>> GetAllAsync(DateTimeOffset? startDate = null, DateTimeOffset? endDate = null)
        {
            if (startDate.HasValue && endDate.HasValue && startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be later than end date.");
            }
            var journeys = _journeys.AsEnumerable();
            if (startDate.HasValue)
            {
                journeys = journeys.Where(j => j.ArrivalTime >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                journeys = journeys.Where(j => j.ArrivalTime <= endDate.Value);
            }
            return Task.FromResult<IEnumerable<Journey>>(journeys.ToList());
        }

        public Task<Journey> GetByIdAsync(int id)
        {
            var journey = _journeys.FirstOrDefault(j => j.Id == id);
            if (journey == null)
                throw new KeyNotFoundException($"Journey with id {id} not found");
            return Task.FromResult(journey);
        }

        public Task<Journey> UpdateAsync(Journey obj)
        {
            var existingJourney = _journeys.FirstOrDefault(j => j.Id == obj.Id);
            if (existingJourney == null)
            {
                throw new KeyNotFoundException($"Journey with id {obj.Id} not found");
            }

            if (_journeys.Any(j => j.Id != obj.Id && j.ArrivalTime.Date == obj.ArrivalTime.Date))
            {
                throw new InvalidOperationException("A journey already exists for this date.");
            }

            existingJourney.ArrivalTime = obj.ArrivalTime;
            existingJourney.StartLocation = obj.StartLocation;
            existingJourney.Destination = obj.Destination;
            existingJourney.PrepMinutes = obj.PrepMinutes;
            existingJourney.JourneyMinutes = obj.JourneyMinutes;
            existingJourney.AlarmActive = obj.AlarmActive;

            return Task.FromResult(existingJourney);
        }
    }
}
