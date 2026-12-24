using FluentAssertions;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application.Features.Destinations.Queries.List;
using TravelingApp.Application._Shared.Interfaces;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Queries
{
    [TestFixture]
    public class ListDestinationsQueryHandlerTests
    {
        [Test]
        public async Task Handle_Should_Return_The_Page_Of_The_Requested_Category_With_The_Total()
        {
            var query = new ListDestinationsQuery { Category = "city" };
            var repository = new Mock<IDestinationRepository>();
            repository.Setup(r => r.ListAsync(query, "city", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Destination>([DestinationMother.Create("B"), DestinationMother.Create("C")], 12));
            var handler = new ListDestinationsQueryHandler(repository.Object, TestMapper.Create());

            var result = await handler.Handle(query, CancellationToken.None);

            result.Count.Should().Be(12);
            result.Data.Select(d => d.Name).Should().Equal("B", "C");
        }

        [Test]
        public void CacheKey_Should_Change_With_Every_Filter()
        {
            string[] keys =
            [
                GetCacheKey(new ListDestinationsQuery()),
                GetCacheKey(new ListDestinationsQuery { PageIndex = 2 }),
                GetCacheKey(new ListDestinationsQuery { PageSize = 50 }),
                GetCacheKey(new ListDestinationsQuery { OrderBy = "Name" }),
                GetCacheKey(new ListDestinationsQuery { OrderByAsc = false }),
                GetCacheKey(new ListDestinationsQuery { Category = "city" })
            ];

            keys.Should().OnlyHaveUniqueItems();
            keys.Should().AllSatisfy(key => key.Should().StartWith("Destinations:"));
        }

        private static string GetCacheKey(ICacheableQuery query)
        {
            return query.CacheKey;
        }
    }
}
