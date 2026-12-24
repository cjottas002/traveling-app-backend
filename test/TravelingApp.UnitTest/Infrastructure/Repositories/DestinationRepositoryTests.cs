using System.Net.Sockets;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Repositories;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Repositories
{
    [TestFixture]
    public class DestinationRepositoryTests
    {
        private string _databaseName = null!;
        private TravelingAppDbContext _dbContext = null!;
        private DestinationRepository _repository = null!;

        [SetUp]
        public void Setup()
        {
            _databaseName = Guid.NewGuid().ToString();
            _dbContext = TestDbContext.Create(_databaseName);
            _repository = new DestinationRepository(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task GetByIdAsync_Should_Return_The_Requested_Destination_Or_Null()
        {
            var bergen = DestinationMother.Create("Bergen");
            await StoreAsync(bergen, DestinationMother.Create("Oslo"));

            (await _repository.GetByIdAsync(bergen.Id, CancellationToken.None))!.Name.Should().Be("Bergen");
            (await _repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None)).Should().BeNull();
        }

        [Test]
        public async Task SaveChangesAsync_Should_Store_Additions_Changes_And_Removals()
        {
            var changed = DestinationMother.Create("Bergen");
            var removed = DestinationMother.Create("Oslo");
            await StoreAsync(changed, removed);

            _repository.Add(DestinationMother.Create("Rif"));
            (await _repository.GetByIdAsync(changed.Id, CancellationToken.None))!.Name = "Changed";
            _repository.Remove((await _repository.GetByIdAsync(removed.Id, CancellationToken.None))!);
            await _repository.SaveChangesAsync(CancellationToken.None);

            await using var otherContext = TestDbContext.Create(_databaseName);
            otherContext.Destinations.Select(d => d.Name).Should().BeEquivalentTo("Changed", "Rif");
        }

        [Test]
        public async Task ListAsync_Should_Return_The_Requested_Page_With_The_Total()
        {
            await StoreAsync(DestinationMother.Create("C"), DestinationMother.Create("A"), DestinationMother.Create("B"));

            var result = await _repository.ListAsync(
                new FrameworkRequest { PageIndex = 2, PageSize = 2, OrderBy = "Name" }, null, CancellationToken.None);

            result.Total.Should().Be(3);
            result.Items.Select(d => d.Name).Should().Equal("C");
        }

        [TestCase("Name")]
        [TestCase("")]
        public async Task ListAsync_Should_Return_Each_Destination_In_One_Page_When_The_Order_Has_Ties(string orderBy)
        {
            var destinations = new[] { 3, 1, 2 }.Select(CreateWithId).ToArray();
            await StoreAsync(destinations);

            var ids = new List<Guid>();
            foreach (var pageIndex in new[] { 1, 2, 3 })
            {
                var page = await _repository.ListAsync(
                    new FrameworkRequest { PageIndex = pageIndex, PageSize = 1, OrderBy = orderBy }, null, CancellationToken.None);
                ids.AddRange(page.Items.Select(d => d.Id));
            }

            ids.Should().Equal(destinations.Select(d => d.Id).Order());
        }

        [Test]
        public async Task ListAsync_Should_Order_Descending()
        {
            await StoreAsync(DestinationMother.Create("C"), DestinationMother.Create("A"), DestinationMother.Create("B"));

            var result = await _repository.ListAsync(
                new FrameworkRequest { OrderBy = "Name", OrderByAsc = false }, null, CancellationToken.None);

            result.Items.Select(d => d.Name).Should().Equal("C", "B", "A");
        }

        [Test]
        public async Task ListAsync_Should_Filter_By_Category_Ignoring_Case()
        {
            await StoreAsync(DestinationMother.Create("B", "city"), DestinationMother.Create("A", "beach"), DestinationMother.Create("C", "city"));

            var result = await _repository.ListAsync(new FrameworkRequest { OrderBy = "Name" }, "CITY", CancellationToken.None);

            result.Total.Should().Be(2);
            result.Items.Select(d => d.Name).Should().Equal("B", "C");
        }

        /// <summary>
        /// La base en memoria acepta consultas que PostgreSQL no puede ejecutar. Aquí se usa el proveedor real sin servidor:
        /// la consulta debe traducirse a SQL y fallar solo al conectar.
        /// </summary>
        [Test]
        public async Task ListAsync_Should_Be_Translatable_To_Sql()
        {
            var options = new DbContextOptionsBuilder<TravelingAppDbContext>().UseNpgsql("Host=127.0.0.1;Port=1;Timeout=1").Options;
            await using var dbContext = new TravelingAppDbContext(options, new ConfigurationBuilder().Build());
            var repository = new DestinationRepository(dbContext);

            var act = () => repository.ListAsync(new FrameworkRequest { OrderBy = "Name" }, "city", CancellationToken.None);

            var exception = (await act.Should().ThrowAsync<Exception>()).Which;
            exception.GetBaseException().Should().BeOfType<SocketException>();
        }

        private static Destination CreateWithId(int number)
        {
            var destination = DestinationMother.Create();
            destination.Id = Guid.Parse($"00000000-0000-0000-0000-{number:D12}");
            return destination;
        }

        private async Task StoreAsync(params Destination[] destinations)
        {
            await using var otherContext = TestDbContext.Create(_databaseName);
            otherContext.Destinations.AddRange(destinations);
            await otherContext.SaveChangesAsync();
        }
    }
}
