using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Seeding;

namespace TravelingApp.UnitTest.Infrastructure.Seeding
{
    [TestFixture]
    public class DataGeneratorTests
    {
        private ServiceProvider _provider = null!;
        private TravelingAppDbContext _dbContext = null!;
        private DataGenerator _generator = null!;

        [SetUp]
        public void Setup()
        {
            var databaseName = Guid.NewGuid().ToString();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
            services.AddDbContext<TravelingAppDbContext>(options => options.UseInMemoryDatabase(databaseName));
            services.AddIdentityCore<User>().AddRoles<IdentityRole>().AddEntityFrameworkStores<TravelingAppDbContext>();

            _provider = services.BuildServiceProvider();
            _dbContext = _provider.GetRequiredService<TravelingAppDbContext>();
            _generator = new DataGenerator(
                _dbContext,
                _provider.GetRequiredService<UserManager<User>>(),
                _provider.GetRequiredService<RoleManager<IdentityRole>>());
        }

        [TearDown]
        public void TearDown()
        {
            _provider.Dispose();
        }

        [Test]
        public async Task SeedAsync_Should_Include_The_Destinations_Bundled_In_The_App()
        {
            await _generator.SeedAsync();

            var destinations = await _dbContext.Destinations.ToDictionaryAsync(d => d.Id, d => d.Name);

            destinations.Should().HaveCount(4);
            destinations[Guid.Parse("a1b2c3d4-0001-0001-0001-000000000001")].Should().Be("Playa de Cancún");
            destinations[Guid.Parse("a1b2c3d4-0001-0001-0001-000000000002")].Should().Be("Alpes Suizos");
        }

        [Test]
        public async Task SeedAsync_Should_Not_Duplicate_Data_When_It_Runs_Again()
        {
            await _generator.SeedAsync();

            await _generator.SeedAsync();

            (await _dbContext.Destinations.CountAsync()).Should().Be(4);
            (await _dbContext.Users.CountAsync()).Should().Be(2);
        }
    }
}
