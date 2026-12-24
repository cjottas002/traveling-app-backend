using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Create;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class CreateDestinationCommandHandlerTests
    {
        private Mock<IDestinationRepository> _repository = null!;
        private CreateDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "1234567A")]));
            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = user } };

            _repository = new Mock<IDestinationRepository>();
            _handler = new CreateDestinationCommandHandler(_repository.Object, TestMapper.Create(), httpContextAccessor);
        }

        [Test]
        public async Task Handle_Should_Store_The_Destination_With_The_Id_Of_The_Client_And_Its_Author()
        {
            var id = Guid.NewGuid();

            var result = await _handler.Handle(CreateCommand(id), CancellationToken.None);

            result.Data!.Id.Should().Be(id);
            _repository.Verify(r => r.Add(It.Is<Destination>(d => d.Id == id && d.Name == "Bergen" && d.CreatedBy == "1234567A")), Times.Once);
            _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_The_Existing_Destination_When_The_Same_Id_Is_Sent_Again()
        {
            var existing = DestinationMother.Create("Stored");
            _repository.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

            var result = await _handler.Handle(CreateCommand(existing.Id), CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data!.Name.Should().Be("Stored");
            _repository.Verify(r => r.Add(It.IsAny<Destination>()), Times.Never);
            _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task Handle_Should_Generate_An_Id_When_The_Client_Does_Not_Send_A_Valid_One(bool sendEmptyId)
        {
            var result = await _handler.Handle(CreateCommand(sendEmptyId ? Guid.Empty : null), CancellationToken.None);

            result.Data!.Id.Should().NotBeEmpty();
        }

        private static CreateDestinationCommand CreateCommand(Guid? id) =>
            new() { Id = id, Name = "Bergen", Country = "Noruega", Category = "city" };
    }
}
