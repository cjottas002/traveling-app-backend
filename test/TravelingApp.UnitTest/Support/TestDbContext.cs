using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using TravelingApp.Infrastructure.Context;

namespace TravelingApp.UnitTest.Support
{
    /// <summary>Crea el contexto real sobre una base de datos en memoria, distinta en cada llamada salvo que se indique su nombre.</summary>
    internal static class TestDbContext
    {
        public static TravelingAppDbContext Create(string? databaseName = null, params IInterceptor[] interceptors) =>
            new(new DbContextOptionsBuilder<TravelingAppDbContext>()
                    .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
                    .AddInterceptors(interceptors)
                    .Options,
                new ConfigurationBuilder().Build());
    }
}
