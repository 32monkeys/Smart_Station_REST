using Smart_Station_REST.Models;

namespace Smart_Station_REST.Repositories
{
    public class JourneyRepository : IRepository<Journey>
    {
        private readonly List<Journey> _journeys = new List<Journey>();

        public Journey Add(Journey obj)
        {
            _journeys.Add(obj);
            return obj;
        }

        public Journey Delete(int id)
        {
            Journey? journeyToDelete = _journeys.FirstOrDefault(j => j.Id == id);
            if (journeyToDelete != null)
            {
                _journeys.Remove(journeyToDelete);
                return journeyToDelete;
            }
            else
            {
                throw new KeyNotFoundException($"Journey with ID {id} not found.");
            }
        }

        public IEnumerable<Journey> GetAll()
        {
            return _journeys.ToList();
        }

        public Journey GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Journey Update(Journey obj)
        {
            Journey? updatedJourney = _journeys.FirstOrDefault(j => j.Id == obj.Id);
            if (updatedJourney != null)
            {
                updatedJourney.StartLocation = obj.StartLocation;
                updatedJourney.Destination = obj.Destination;
                return updatedJourney;
            }
            else
            {
                throw new KeyNotFoundException($"Journey with ID {obj.Id} not found.");
            }
        }
    }
}
