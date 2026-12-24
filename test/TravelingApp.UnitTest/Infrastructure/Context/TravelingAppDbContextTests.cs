using FluentAssertions;
using NUnit.Framework;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Context
{
    [TestFixture]
    public class TravelingAppDbContextTests
    {
        [Test]
        public async Task SaveChangesAsync_Should_Refresh_UpdatedAt_Only_In_Modified_Entities()
        {
            await using var dbContext = TestDbContext.Create();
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
