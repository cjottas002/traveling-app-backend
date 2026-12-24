using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Interceptors;

namespace TravelingApp.Infrastructure.DependencyInjection
{
    public static class RegisterDbService
    {
        public static void RegisterDbServices(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnection = configuration.GetConnectionString("RedisDbConnection") ?? "localhost:6379";
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(CreateRedisOptions(redisConnection)));

            services.AddScoped<CacheInvalidationInterceptor>();

            services.AddDbContext<TravelingAppDbContext>((sp, options) =>
            {
                var connectionString = configuration.GetConnectionString("TravelingAppDbConnection") ?? string.Empty;
                options.UseNpgsql(connectionString, npgsql =>
                {
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "TravelingApp");
                });

                var interceptor = sp.GetRequiredService<CacheInvalidationInterceptor>();
                options.AddInterceptors(interceptor);
            });
        }

        /// <summary>La caché es prescindible: sin Redis, la API arranca, responde sin esperar y vuelve a usarlo cuando esté disponible.</summary>
        private static ConfigurationOptions CreateRedisOptions(string redisConnection)
        {
            var options = ConfigurationOptions.Parse(redisConnection);
            options.AbortOnConnectFail = false;
            options.BacklogPolicy = BacklogPolicy.FailFast;
            return options;
        }
    }
}
