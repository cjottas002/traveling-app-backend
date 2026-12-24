using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Extensions;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Extensions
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
        public void Page_Should_Apply_The_Descending_Order_To_Every_Field()
        {
            var result = _destinations.Page(10, 1, "Category, Name", false);

            result.Select(d => d.Name).Should().Equal("B", "A", "C");
        }

        [Test]
        public void Page_Should_Accept_Semicolons_And_Ignore_Empty_Fields()
        {
            var result = _destinations.Page(10, 1, " ; Category ;, Name;", true);

            result.Select(d => d.Name).Should().Equal("C", "A", "B");
        }

        [TestCase(null)]
        [TestCase(" ")]
        [TestCase(",;")]
        public void Page_Should_Keep_The_Original_Order_Without_Fields(string? orderBy)
        {
            var result = _destinations.Page(2, 1, orderBy, true);

            result.Select(d => d.Name).Should().Equal("B", "C");
        }

        [Test]
        public void OrderBy_Should_Follow_Nested_Properties()
        {
            var destinations = new[] { DestinationMother.Create("Oslo"), DestinationMother.Create("Rif") }.AsQueryable();

            destinations.OrderBy("Name.Length").Select(d => d.Name).Should().Equal("Rif", "Oslo");
        }

        [Test]
        public void OrderBy_Should_Reject_An_Empty_Field()
        {
            var act = () => _destinations.OrderBy(" ");

            act.Should().Throw<ArgumentException>().WithParameterName("fieldName");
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
