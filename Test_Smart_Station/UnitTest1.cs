using Smart_Station_REST.Models;
using Smart_Station_REST.Repositories;

namespace Test_Smart_Station
{
    public class JourneyRepositoryTest
    {
        [Fact]
        public async Task GetAll_Should_Return_All_Journeys()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            var journey1 = new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"), Destination = "København H", PrepMinutes = 15 };
            var journey2 = new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-02T08:30:00+01:00"), Destination = "Nørreport", PrepMinutes = 10 };
            await journeyRepository.AddAsync(journey1);
            await journeyRepository.AddAsync(journey2);

            // Act
            var allJourneys = await journeyRepository.GetAllAsync();

            // Assert
            Assert.Contains(journey1, allJourneys);
            Assert.Contains(journey2, allJourneys);
        }
        
        [Fact]
        public async Task AddJourney_Should_Add_Journey_To_Repository()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            var journey = new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"), Destination = "København H", PrepMinutes = 15 };

            // Act
            var createdJourney = await journeyRepository.AddAsync(journey);

            // Assert
            bool journeyExists = (await journeyRepository.GetAllAsync()).Contains(journey);
            Assert.True(journeyExists);
            Assert.Equal(1, createdJourney.Id);
        }

        [Fact]
        public async Task AddJourney_Should_Throw_When_Date_Already_Exists()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            await journeyRepository.AddAsync(new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"), Destination = "København H", PrepMinutes = 15 });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await journeyRepository.AddAsync(
                new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T12:00:00+01:00"), Destination = "Nørreport", PrepMinutes = 5 }));
        }

        [Fact]
        public async Task AddJourney_Should_Throw_When_All_Properties_Already_Exist()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            await journeyRepository.AddAsync(new Journey
            {
                ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"),
                Destination = "København H",
                PrepMinutes = 15
            });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await journeyRepository.AddAsync(new Journey
                {
                    ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"),
                    Destination = "København H",
                    PrepMinutes = 15
                }));
        }

        [Fact]
        public async Task AddJourney_Should_Allow_Same_Alarm_Properties_On_Another_Date()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            await journeyRepository.AddAsync(new Journey
            {
                ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"),
                Destination = "København H",
                PrepMinutes = 15
            });

            // Act
            var journey = await journeyRepository.AddAsync(new Journey
            {
                ArrivalTime = DateTimeOffset.Parse("2026-12-02T08:30:00+01:00"),
                Destination = "København H",
                PrepMinutes = 15
            });

            // Assert
            Assert.Equal(2, (await journeyRepository.GetAllAsync()).Count());
            Assert.Equal(2, journey.Id);
        }

        [Fact]
        public async Task UpdateJourney_Should_Update_Existing_Journey()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            var createdJourney = await journeyRepository.AddAsync(
                new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"), Destination = "København H", PrepMinutes = 15 });

            // Act
            var updatedJourney = await journeyRepository.UpdateAsync(new Journey
            {
                Id = createdJourney.Id,
                ArrivalTime = DateTimeOffset.Parse("2026-12-01T09:30:00+01:00"),
                Destination = "Lyngby St.",
                PrepMinutes = 10
            });

            // Assert
            Assert.Equal("Lyngby St.", updatedJourney.Destination);
            Assert.Equal(10, updatedJourney.PrepMinutes);
            Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00+01:00"), updatedJourney.ArrivalTime);
        }

        [Fact]
        public async Task DeleteJourney_Should_Remove_Existing_Journey()
        {
            // Arrange
            var journeyRepository = new JourneyRepository();
            var createdJourney = await journeyRepository.AddAsync(
                new Journey { ArrivalTime = DateTimeOffset.Parse("2026-12-01T08:30:00+01:00"), Destination = "København H", PrepMinutes = 15 });

            // Act
            await journeyRepository.DeleteAsync(createdJourney.Id);

            // Assert
            Assert.Empty(await journeyRepository.GetAllAsync());
        }
    }
}
