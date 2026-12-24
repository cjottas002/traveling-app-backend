using Microsoft.EntityFrameworkCore;
using TravelingApp.Application.Abstractions;
using TravelingApp.Domain.Entities;

namespace TravelingApp.UnitTest.Support
{
    internal class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options), IAppDbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Destination> Destinations { get; set; }

        public static TestDbContext Create() =>
            new(new DbContextOptionsBuilder<TestDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    }
}
