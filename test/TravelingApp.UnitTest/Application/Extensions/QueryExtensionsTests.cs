using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Extensions;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Extensions
{
    [TestFixture]
    public class QueryExtensionsTests
    {
        private readonly IQueryable<Destination> _destinations = new[]
        {
            DestinationMother.Create("B", "city"),
            DestinationMother.Create("C", "beach"),
            DestinationMother.Create("A", "city")
        }.AsQueryable();

        [Test]
        public void Page_Should_Order_By_Several_Fields()
        {
            var result = _destinations.Page(10, 1, "Category, Name", true);

            result.Select(d => d.Name).Should().Equal("C", "A", "B");
        }

        [Test]
        public void Page_Should_Be_Empty_After_The_Last_One()
        {
            _destinations.Page(2, 3, "Name", true).Should().BeEmpty();
        }

        [TestCase(0, 1)]
        [TestCase(10, 0)]
        [TestCase(10, -1)]
        public void Page_Should_Reject_Invalid_Limits(int pageSize, int pageIndex)
        {
            var act = () => _destinations.Page(pageSize, pageIndex, "Name", true);

            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void Page_Should_Reject_Unknown_Fields()
        {
            var act = () => _destinations.Page(10, 1, "Missing", true);

            act.Should().Throw<InvalidOperationException>().WithMessage("*Missing*");
        }
    }
}
