using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Update;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class UpdateDestinationCommandHandlerTests
    {
        private TestDbContext _dbContext = null!;
        private UpdateDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _dbContext = TestDbContext.Create();
            _handler = new UpdateDestinationCommandHandler(_dbContext, TestMapper.Create());
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task Handle_Should_Update_The_Editable_Fields_And_Keep_The_Author()
        {
            var destination = DestinationMother.Create();
            _dbContext.Destinations.Add(destination);
            await _dbContext.SaveChangesAsync();
            var command = new UpdateDestinationCommand
            {
                Id = destination.Id, Name = "Oslo", Description = "Capital", Country = "Norge", ImageUrl = "https://new", Category = "nature"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data!.Name.Should().Be("Oslo");
            var stored = await _dbContext.Destinations.AsNoTracking().SingleAsync();
            stored.Should().BeEquivalentTo(new
            {
                command.Id, command.Name, command.Description, command.Country, command.ImageUrl, command.Category,
                CreatedBy = "1234567A"
            });
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_Destination_Does_Not_Exist()
        {
            var result = await _handler.Handle(new UpdateDestinationCommand { Id = Guid.NewGuid() }, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Errors.Should().ContainSingle().Which.MemberNames.Should().Contain("Id");
        }
    }
}
