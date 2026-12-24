using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using StackExchange.Redis;
using TravelingApp.Application.Features.Destinations.Models;
using TravelingApp.Infrastructure.Services;

namespace TravelingApp.UnitTest.Infrastructure.Services
{
    [TestFixture]
    public class RedisCacheServiceTests
    {
        private readonly Mock<IConnectionMultiplexer> _redis = new();

        [Test]
        public async Task GetAsync_Should_Return_What_SetAsync_Stored()
        {
            var service = CreateService(new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));
            var response = new DestinationResponse { Data = [new DestinationDto { Name = "Bergen" }], Count = 12 };

            await service.SetAsync("Destinations:1", response, 5d, 10d);
            var cached = await service.GetAsync<DestinationResponse>("Destinations:1");

            cached.Should().BeEquivalentTo(response);
        }

        [Test]
        public async Task GetAsync_Should_Return_Default_When_The_Key_Is_Missing()
        {
            var service = CreateService(new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

            (await service.GetAsync<DestinationResponse>("missing")).Should().BeNull();
        }

        [Test]
        public async Task Should_Keep_Working_When_Redis_Is_Down()
        {
            var cache = new Mock<IDistributedCache>();
            cache.Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new TimeoutException());
            cache.Setup(c => c.SetAsync(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TimeoutException());
            _redis.Setup(r => r.GetServers()).Throws(new TimeoutException());
            var service = CreateService(cache.Object);

            var act = async () =>
            {
                (await service.GetAsync<string>("key")).Should().BeNull();
                await service.SetAsync("key", "value", 5d, 10d);
                await service.RemoveByPrefixAsync("Destinations:");
            };

            await act.Should().NotThrowAsync();
        }

        private RedisCacheService CreateService(IDistributedCache cache) =>
            new(cache, _redis.Object, NullLogger<RedisCacheService>.Instance);
    }
}
