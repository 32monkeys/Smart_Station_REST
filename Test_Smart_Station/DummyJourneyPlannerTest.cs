using Smart_Station_REST.Models;
using Smart_Station_REST.Services;

namespace Test_Smart_Station
{
    public class DummyJourneyPlannerTest
    {
        [Fact]
        public async Task PlanAsync_Should_Calculate_Departure_And_Preparation_Times()
        {
            var planner = new DummyRejseplanenJourneyPlanner();
            var request = new JourneyUpsertRequest
            {
                ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"),
                JourneyMinutes = 30,
                PrepMinutes = 15,
            };

            var plan = await planner.PlanAsync(request);

            Assert.Equal("Dummy Rejseplanen", plan.Provider);
            Assert.Equal(DateTimeOffset.Parse("2026-12-01T08:00:00+01:00"), plan.DepartureTime);
            Assert.Equal(DateTimeOffset.Parse("2026-12-01T07:45:00+01:00"), plan.PreparationStartTime);
        }
    }
}
