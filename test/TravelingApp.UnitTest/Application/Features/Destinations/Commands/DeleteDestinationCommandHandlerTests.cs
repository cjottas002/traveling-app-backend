using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Delete;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class DeleteDestinationCommandHandlerTests
    {
        private TestDbContext _dbContext = null!;
        private DeleteDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _dbContext = TestDbContext.Create();
            _handler = new DeleteDestinationCommandHandler(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task Handle_Should_Delete_Only_The_Requested_Destination()
        {
            var deleted = DestinationMother.Create("Bergen");
            _dbContext.Destinations.AddRange(deleted, DestinationMother.Create("Oslo"));
            await _dbContext.SaveChangesAsync();

            var result = await _handler.Handle(new DeleteDestinationCommand { Id = deleted.Id }, CancellationToken.None);

            result.Success.Should().BeTrue();
            (await _dbContext.Destinations.SingleAsync()).Name.Should().Be("Oslo");
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_Destination_Does_Not_Exist()
        {
            var result = await _handler.Handle(new DeleteDestinationCommand { Id = Guid.NewGuid() }, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Errors.Should().ContainSingle().Which.MemberNames.Should().Contain("Id");
        }
    }
}
