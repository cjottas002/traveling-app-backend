using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Create;
using TravelingApp.Application.Mappings;
using TravelingApp.UnitTest.Application.Features.Users.Queries;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Commands
{
    [TestFixture]
    public class CreateDestinationCommandHandlerTests
    {
        private TestDbContext _dbContext = null!;
        private CreateDestinationCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            var mapper = new MapperConfiguration(
                cfg => cfg.AddProfile(new DestinationProfile()),
                new NullLoggerFactory()).CreateMapper();

            var options = new DbContextOptionsBuilder<TestDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new TestDbContext(options);
            _handler = new CreateDestinationCommandHandler(_dbContext, mapper, new HttpContextAccessor());
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task Handle_Should_Keep_The_Id_Sent_By_The_Client()
        {
            var id = Guid.NewGuid();

            var result = await _handler.Handle(CreateCommand(id), CancellationToken.None);

            result.Data!.Id.Should().Be(id);
            (await _dbContext.Destinations.SingleAsync()).Id.Should().Be(id);
        }

        [Test]
        public async Task Handle_Should_Not_Duplicate_When_The_Same_Id_Is_Sent_Again()
        {
            var id = Guid.NewGuid();
            await _handler.Handle(CreateCommand(id), CancellationToken.None);

            var result = await _handler.Handle(CreateCommand(id), CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data!.Id.Should().Be(id);
            (await _dbContext.Destinations.CountAsync()).Should().Be(1);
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
