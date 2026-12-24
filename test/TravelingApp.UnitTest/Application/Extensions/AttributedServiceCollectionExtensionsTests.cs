using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using TravelingApp.Application.Abstractions;
using TravelingApp.Application.Extensions;
using TravelingApp.Infrastructure;
using TravelingApp.Infrastructure.Services;

namespace TravelingApp.UnitTest.Application.Extensions
{
    [TestFixture]
    public class AttributedServiceCollectionExtensionsTests
    {
        [TestCase(typeof(ICacheService), typeof(RedisCacheService))]
        [TestCase(typeof(IDataSeeder), typeof(DataGenerator))]
        public void AddAttributedServices_Should_Register_The_Marked_Services_Once(Type service, Type implementation)
        {
            var services = new ServiceCollection().AddAttributedServices("TravelingApp");

            var descriptor = services.Should().ContainSingle(d => d.ServiceType == service).Subject;
            descriptor.ImplementationType.Should().Be(implementation);
            descriptor.Lifetime.Should().Be(ServiceLifetime.Scoped);
        }

        [Test]
        public void AddAttributedServices_Should_Register_Nothing_Without_Prefixes()
        {
            new ServiceCollection().AddAttributedServices(" ").Should().BeEmpty();
        }

        [Test]
        public void AddAttributedServices_Should_Skip_The_Excluded_Types()
        {
            var services = new ServiceCollection()
                .AddAttributedServices(["TravelingApp"], [typeof(RedisCacheService).FullName!]);

            services.Should().NotContain(d => d.ServiceType == typeof(ICacheService));
        }
    }
}
