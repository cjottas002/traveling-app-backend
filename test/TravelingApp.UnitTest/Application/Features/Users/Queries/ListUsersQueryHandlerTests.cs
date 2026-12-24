using FluentAssertions;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Users.Interfaces;
using TravelingApp.Application.Features.Users.Queries.ListUsers;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Users.Queries
{
    [TestFixture]
    public class ListUsersQueryHandlerTests
    {
        [Test]
        public async Task Handle_Should_Return_The_Page_With_The_Total()
        {
            var query = new ListUsersQuery();
            var users = new[] { new User { Id = "1", UserName = "user1" }, new User { Id = "2", UserName = "user2" } };
            var repository = new Mock<IUserRepository>();
            repository.Setup(r => r.ListAsync(query, It.IsAny<CancellationToken>())).ReturnsAsync(new PagedResult<User>(users, 5));
            var handler = new ListUsersQueryHandler(repository.Object, TestMapper.Create());

            var result = await handler.Handle(query, CancellationToken.None);

            result.Count.Should().Be(5);
            result.Data.Select(u => u.Username).Should().Equal("user1", "user2");
        }
    }
}
