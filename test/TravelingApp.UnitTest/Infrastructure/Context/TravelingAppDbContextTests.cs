using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using TravelingApp.Infrastructure.Context;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Context
{
    [TestFixture]
    public class TravelingAppDbContextTests
    {
        [Test]
        public async Task SaveChangesAsync_Should_Refresh_UpdatedAt_Only_In_Modified_Entities()
        {
            var options = new DbContextOptionsBuilder<TravelingAppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            await using var dbContext = new TravelingAppDbContext(options, new ConfigurationBuilder().Build());
            var modified = DestinationMother.Create("Bergen");
            var untouched = DestinationMother.Create("Oslo");
            modified.UpdatedAt = untouched.UpdatedAt = DateTime.UnixEpoch;
            dbContext.Destinations.AddRange(modified, untouched);
            await dbContext.SaveChangesAsync();

            modified.Name = "Changed";
            await dbContext.SaveChangesAsync();

            modified.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
            untouched.UpdatedAt.Should().Be(DateTime.UnixEpoch);
        }
    }
}
