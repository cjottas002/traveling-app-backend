using FluentAssertions;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Update;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class UpdateDestinationCommandHandlerTests
    {
        private Mock<IDestinationRepository> _repository = null!;
        private UpdateDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _repository = new Mock<IDestinationRepository>();
            _handler = new UpdateDestinationCommandHandler(_repository.Object, TestMapper.Create());
        }

        [Test]
        public async Task Handle_Should_Update_The_Editable_Fields_And_Keep_The_Author()
        {
            var destination = DestinationMother.Create();
            _repository.Setup(r => r.GetByIdAsync(destination.Id, It.IsAny<CancellationToken>())).ReturnsAsync(destination);
            var command = new UpdateDestinationCommand
            {
                Id = destination.Id, Name = "Oslo", Description = "Capital", Country = "Norge", ImageUrl = "https://new", Category = "nature"
            };

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Data!.Name.Should().Be("Oslo");
            destination.Should().BeEquivalentTo(new
            {
                command.Id, command.Name, command.Description, command.Country, command.ImageUrl, command.Category,
                CreatedBy = "1234567A"
            });
            _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Error_Without_Saving_When_Destination_Does_Not_Exist()
        {
            var result = await _handler.Handle(new UpdateDestinationCommand { Id = Guid.NewGuid() }, CancellationToken.None);

            result.Errors.Should().ContainSingle().Which.MemberNames.Should().Contain("Id");
            _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
