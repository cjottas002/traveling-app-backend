using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Queries.List;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Queries
{
    [TestFixture]
    public class ListDestinationsQueryHandlerTests
    {
        private TestDbContext _dbContext = null!;
        private ListDestinationsQueryHandler _handler = null!;

        [SetUp]
        public async Task Setup()
        {
            _dbContext = TestDbContext.Create();
            _handler = new ListDestinationsQueryHandler(_dbContext, TestMapper.Create());
            _dbContext.Destinations.AddRange(
                DestinationMother.Create("C", "city"),
                DestinationMother.Create("A", "beach"),
                DestinationMother.Create("B", "city"));
            await _dbContext.SaveChangesAsync();
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task Handle_Should_Return_The_Requested_Page_With_The_Total()
        {
            var query = new ListDestinationsQuery { PageIndex = 2, PageSize = 2, OrderBy = "Name" };

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Count.Should().Be(3);
            result.Data.Select(d => d.Name).Should().Equal("C");
        }

        [Test]
        public async Task Handle_Should_Order_Descending()
        {
            var query = new ListDestinationsQuery { OrderBy = "Name", OrderByAsc = false };

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Data.Select(d => d.Name).Should().Equal("C", "B", "A");
        }

        [Test]
        public async Task Handle_Should_Filter_By_Category_Ignoring_Case()
        {
            var query = new ListDestinationsQuery { Category = "CITY", OrderBy = "Name" };

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Count.Should().Be(2);
            result.Data.Select(d => d.Name).Should().Equal("B", "C");
        }

        [Test]
        public void CacheKey_Should_Change_With_Every_Filter()
        {
            string[] keys =
            [
                new ListDestinationsQuery().CacheKey,
                new ListDestinationsQuery { PageIndex = 2 }.CacheKey,
                new ListDestinationsQuery { PageSize = 50 }.CacheKey,
                new ListDestinationsQuery { OrderBy = "Name" }.CacheKey,
                new ListDestinationsQuery { OrderByAsc = false }.CacheKey,
                new ListDestinationsQuery { Category = "city" }.CacheKey
            ];

            keys.Should().OnlyHaveUniqueItems();
            keys.Should().AllSatisfy(key => key.Should().StartWith("Destinations:"));
        }
    }
}
