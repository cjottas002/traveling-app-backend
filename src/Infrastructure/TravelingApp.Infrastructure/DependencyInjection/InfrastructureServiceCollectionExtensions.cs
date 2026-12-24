using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using TravelingApp.Domain.Constants;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Configuration;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Interceptors;

namespace TravelingApp.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

            services.AddRedisCache(configuration);
            services.AddDatabase(configuration);
            services.AddIdentity();

            return services;
        }

        private static void AddRedisCache(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnection = configuration.GetConnectionString("RedisDbConnection") ?? "localhost:6379";
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(CreateRedisOptions(redisConnection)));

            services.AddStackExchangeRedisCache(options =>
            {
                options.InstanceName = $"TravelingApp.Cache:{configuration["ASPNETCORE_ENVIRONMENT"]}:";
            });

            services.AddOptions<RedisCacheOptions>()
                .Configure<IConnectionMultiplexer>((options, redis) => options.ConnectionMultiplexerFactory = () => Task.FromResult(redis));
        }

        /// <summary>La caché es prescindible: sin Redis, la API arranca, responde sin esperar y vuelve a usarlo cuando esté disponible.</summary>
        private static ConfigurationOptions CreateRedisOptions(string redisConnection)
        {
            var options = ConfigurationOptions.Parse(redisConnection);
            options.AbortOnConnectFail = false;
            options.BacklogPolicy = BacklogPolicy.FailFast;
            return options;
        }

        private static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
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

        private static void AddIdentity(this IServiceCollection services)
        {
            services.AddIdentityCore<User>(opt =>
            {
                opt.Password.RequireDigit = true;
                opt.Password.RequiredLength = PasswordPolicy.MinimumLength;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<TravelingAppDbContext>()
            .AddDefaultTokenProviders();
        }
    }
}
