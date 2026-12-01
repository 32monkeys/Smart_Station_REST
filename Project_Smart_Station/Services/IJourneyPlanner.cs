using Smart_Station_REST.Models;

namespace Smart_Station_REST.Services
{
    public interface IJourneyPlanner
    {
        Task<JourneyPlan> PlanAsync(JourneyUpsertRequest request);
    }
}
