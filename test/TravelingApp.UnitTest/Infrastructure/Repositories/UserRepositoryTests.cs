using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Repositories;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Repositories
{
    [TestFixture]
    public class UserRepositoryTests
    {
        [Test]
        public async Task ListAsync_Should_Return_The_Requested_Page_With_The_Total()
        {
            await using var dbContext = TestDbContext.Create();
            dbContext.Users.AddRange(Enumerable.Range(1, 5).Select(i => new User { Id = $"{i}", UserName = $"user{i}" }));
            await dbContext.SaveChangesAsync();

            var result = await new UserRepository(dbContext).ListAsync(
                new FrameworkRequest { PageIndex = 2, PageSize = 2, OrderBy = "UserName" }, CancellationToken.None);

            result.Total.Should().Be(5);
            result.Items.Select(u => u.UserName).Should().Equal("user3", "user4");
        }

        [Test]
        public async Task ListAsync_Should_Be_Empty_Without_Users()
        {
            await using var dbContext = TestDbContext.Create();

            var result = await new UserRepository(dbContext).ListAsync(new FrameworkRequest(), CancellationToken.None);

            result.Total.Should().Be(0);
            result.Items.Should().BeEmpty();
        }
    }
}
