using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using TravelingApp.Api.DependencyInjection;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application.Features.Users.Dtos;
using TravelingApp.Application.Features.Users.Queries.ListUsers;
using TravelingApp.Application._Shared.Behaviors;
using TravelingApp.Infrastructure.DependencyInjection;

namespace TravelingApp.UnitTest.Presentation.DependencyInjection
{
    [TestFixture]
    public class ServiceRegistrationTests
    {
        private WebApplicationBuilder _builder = null!;

        [SetUp]
        public void Setup()
        {
            _builder = WebApplication.CreateBuilder();
            _builder.Configuration["ConnectionStrings:RedisDbConnection"] = "127.0.0.1:1,connectTimeout=200";
            _builder.Services
                .AddApplication()
                .AddInfrastructure(_builder.Configuration)
                .AddPresentation(_builder.Configuration)
                .AddAttributedServices("TravelingApp");
        }

        [Test]
        public void Every_Layer_Should_Register_What_The_Others_Need()
        {
            var build = () => _builder.Services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }).Dispose();

            build.Should().NotThrow();
        }

        [Test]
        public async Task Requests_Should_Be_Validated_Before_Reading_The_Cache()
        {
            await using var provider = _builder.Services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();

            var behaviors = scope.ServiceProvider.GetServices<IPipelineBehavior<ListUsersQuery, UserResponse>>();

            behaviors.Select(b => b.GetType().GetGenericTypeDefinition())
                .Should().ContainInOrder(typeof(ValidationBehavior<,>), typeof(CachingBehavior<,>));
        }
    }
}
