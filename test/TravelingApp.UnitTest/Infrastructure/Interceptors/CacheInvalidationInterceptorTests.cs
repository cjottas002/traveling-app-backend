using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Abstractions;
using TravelingApp.Infrastructure.Interceptors;
using TravelingApp.UnitTest.Support;

namespace TravelingApp.UnitTest.Infrastructure.Interceptors
{
    [TestFixture]
    public class CacheInvalidationInterceptorTests
    {
        private Mock<ICacheService> _cacheService = null!;
        private TestDbContext _dbContext = null!;

        [SetUp]
        public void Setup()
        {
            _cacheService = new Mock<ICacheService>();
            _dbContext = new TestDbContext(new DbContextOptionsBuilder<TestDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .AddInterceptors(new CacheInvalidationInterceptor(_cacheService.Object))
                .Options);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task Should_Invalidate_The_Changed_Entity_Once_When_Adding_Updating_And_Deleting()
        {
            var destination = DestinationMother.Create();

            _dbContext.Destinations.AddRange(destination, DestinationMother.Create("Oslo"));
            await _dbContext.SaveChangesAsync();
            VerifyInvalidations(1);

            destination.Name = "Changed";
            await _dbContext.SaveChangesAsync();
            VerifyInvalidations(2);

            _dbContext.Destinations.Remove(destination);
            await _dbContext.SaveChangesAsync();
            VerifyInvalidations(3);
        }

        [Test]
        public async Task Should_Not_Invalidate_Anything_Without_Changes()
        {
            await _dbContext.SaveChangesAsync();

            _cacheService.Verify(c => c.RemoveByPrefixAsync(It.IsAny<string>()), Times.Never);
        }

        private void VerifyInvalidations(int times)
        {
            _cacheService.Verify(c => c.RemoveByPrefixAsync("Destinations:"), Times.Exactly(times));
            _cacheService.VerifyNoOtherCalls();
        }
    }
}
