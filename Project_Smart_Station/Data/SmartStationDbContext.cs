using Microsoft.EntityFrameworkCore;
using Smart_Station_REST.Models;

namespace Smart_Station_REST.Data
{
    public class SmartStationDbContext : DbContext
    {
        public SmartStationDbContext(DbContextOptions<SmartStationDbContext> options) : base(options) { }

        public DbSet<Journey> Journeys { get; set; }

    }
}