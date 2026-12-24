using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application.Features.Users.Interfaces;
using TravelingApp.Application._Shared.Interfaces;
using TravelingApp.Infrastructure.Repositories;
using TravelingApp.Infrastructure.Seeding;
using TravelingApp.Infrastructure.Services;

namespace TravelingApp.UnitTest.Application.DependencyInjection
{
    [TestFixture]
    public class AttributedServiceCollectionExtensionsTests
    {
        [TestCase(typeof(ICacheService), typeof(RedisCacheService))]
        [TestCase(typeof(IDataSeeder), typeof(DataGenerator))]
        [TestCase(typeof(IDestinationRepository), typeof(DestinationRepository))]
        [TestCase(typeof(IUserRepository), typeof(UserRepository))]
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
