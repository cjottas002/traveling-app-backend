using FluentAssertions;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Delete;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class DeleteDestinationCommandHandlerTests
    {
        private Mock<IDestinationRepository> _repository = null!;
        private DeleteDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _repository = new Mock<IDestinationRepository>();
            _handler = new DeleteDestinationCommandHandler(_repository.Object);
        }

        [Test]
        public async Task Handle_Should_Remove_The_Destination_And_Save()
        {
            var destination = DestinationMother.Create();
            _repository.Setup(r => r.GetByIdAsync(destination.Id, It.IsAny<CancellationToken>())).ReturnsAsync(destination);

            var result = await _handler.Handle(new DeleteDestinationCommand { Id = destination.Id }, CancellationToken.None);

            result.Success.Should().BeTrue();
            _repository.Verify(r => r.Remove(destination), Times.Once);
            _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_Destination_Does_Not_Exist()
        {
            var result = await _handler.Handle(new DeleteDestinationCommand { Id = Guid.NewGuid() }, CancellationToken.None);

            result.Errors.Should().ContainSingle().Which.MemberNames.Should().Contain("Id");
            _repository.Verify(r => r.Remove(It.IsAny<Destination>()), Times.Never);
        }
    }
}
