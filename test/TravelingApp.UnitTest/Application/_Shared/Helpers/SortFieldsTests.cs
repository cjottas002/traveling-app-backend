using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application._Shared.Helpers;

namespace TravelingApp.UnitTest.Application._Shared.Helpers
{
    [TestFixture]
    public class SortFieldsTests
    {
        [Test]
        public void Split_Should_Accept_Commas_And_Semicolons_And_Ignore_Empty_Fields()
        {
            SortFields.Split(" ; Category ,, Name;").Should().Equal("Category", "Name");
        }

        [TestCase(null)]
        [TestCase(" ")]
        [TestCase(",;")]
        public void Split_Should_Be_Empty_Without_Fields(string? orderBy)
        {
            SortFields.Split(orderBy).Should().BeEmpty();
        }
    }
}
