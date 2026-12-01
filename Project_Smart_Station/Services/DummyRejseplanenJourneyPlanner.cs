using Smart_Station_REST.Models;

namespace Smart_Station_REST.Services
{
    public class DummyRejseplanenJourneyPlanner : IJourneyPlanner
    {
        public Task<JourneyPlan> PlanAsync(JourneyUpsertRequest request)
        {
            var arrivalTime = request.ArrivalTime!.Value;
            var departureTime = arrivalTime.AddMinutes(-request.JourneyMinutes);

            return Task.FromResult(new JourneyPlan
            {
                Provider = "Dummy Rejseplanen",
                ArrivalTime = arrivalTime,
                DepartureTime = departureTime,
                PreparationStartTime = departureTime.AddMinutes(-request.PrepMinutes),
                JourneyMinutes = request.JourneyMinutes,
                PrepMinutes = request.PrepMinutes,
            });
        }
    }
}
