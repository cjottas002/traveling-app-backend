using FluentAssertions;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application.Features.Destinations.Queries.GetById;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Queries
{
    [TestFixture]
    public class GetDestinationByIdQueryHandlerTests
    {
        private Mock<IDestinationRepository> _repository = null!;
        private GetDestinationByIdQueryHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            _repository = new Mock<IDestinationRepository>();
            _handler = new GetDestinationByIdQueryHandler(_repository.Object, TestMapper.Create());
        }

        [Test]
        public async Task Handle_Should_Return_The_Requested_Destination()
        {
            var destination = DestinationMother.Create("Bergen");
            _repository.Setup(r => r.GetByIdAsync(destination.Id, It.IsAny<CancellationToken>())).ReturnsAsync(destination);

            var result = await _handler.Handle(new GetDestinationByIdQuery { Id = destination.Id }, CancellationToken.None);

            result.Count.Should().Be(1);
            result.Data!.Id.Should().Be(destination.Id);
            result.Data.Name.Should().Be("Bergen");
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_Destination_Does_Not_Exist()
        {
            var result = await _handler.Handle(new GetDestinationByIdQuery { Id = Guid.NewGuid() }, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Data.Should().BeNull();
        }
    }
}
