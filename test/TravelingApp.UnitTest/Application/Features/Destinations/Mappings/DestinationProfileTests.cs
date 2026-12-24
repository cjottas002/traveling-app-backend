using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Domain.Entities;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Mappings
{
    [TestFixture]
    public class DestinationProfileTests
    {
        [Test]
        public void Configuration_Should_Be_Valid()
        {
            TestMapper.Create().ConfigurationProvider.AssertConfigurationIsValid();
        }

        [Test]
        public void Should_Map_Dates_To_Unix_Milliseconds()
        {
            var destination = new Destination { CreatedAt = DateTime.UnixEpoch.AddSeconds(1), UpdatedAt = DateTime.UnixEpoch.AddSeconds(2) };

            var dto = TestMapper.Create().Map<DestinationDto>(destination);

            dto.Id.Should().Be(destination.Id);
            dto.CreatedAt.Should().Be(1000);
            dto.UpdatedAt.Should().Be(2000);
        }
    }
}
