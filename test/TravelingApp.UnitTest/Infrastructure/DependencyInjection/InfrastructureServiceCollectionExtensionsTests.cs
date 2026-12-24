using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using StackExchange.Redis;
using TravelingApp.Infrastructure.DependencyInjection;

namespace TravelingApp.UnitTest.Infrastructure.DependencyInjection
{
    [TestFixture]
    public class InfrastructureServiceCollectionExtensionsTests
    {
        [Test]
        public async Task Redis_Should_Be_Optional_And_Fail_Without_Waiting()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:RedisDbConnection"] = "127.0.0.1:1,connectTimeout=200" })
                .Build();
            var services = new ServiceCollection();
            services.AddInfrastructure(configuration);
            await using var provider = services.BuildServiceProvider();

            var redis = provider.GetRequiredService<IConnectionMultiplexer>();
            var read = async () => await redis.GetDatabase().StringGetAsync("key");

            redis.IsConnected.Should().BeFalse();
            await read.Should().ThrowAsync<RedisConnectionException>();
        }
    }
}
