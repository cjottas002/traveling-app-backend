using System.Security.Claims;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Configuration;
using TravelingApp.Infrastructure.Services;

namespace TravelingApp.UnitTest.Infrastructure.Services
{
    [TestFixture]
    public class JwtTokenServiceTests
    {
        private readonly JwtOptions _options = new()
        {
            Key = "super-secret-key-at-least-32-chars-long!",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpireMinutes = 5
        };

        [Test]
        public async Task CreateToken_Should_Sign_The_Identity_And_The_Roles_Of_The_User()
        {
            var user = new User { Id = "123", UserName = "admin", Email = "admin@test.com" };

            var token = new JwtTokenService(Options.Create(_options)).CreateToken(user, ["Admin", "Supplier"]);

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidIssuer = _options.Issuer,
                ValidAudience = _options.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key!))
            });
            result.IsValid.Should().BeTrue();
            result.ClaimsIdentity.FindFirst(ClaimTypes.NameIdentifier)!.Value.Should().Be("123");
            result.ClaimsIdentity.FindAll(ClaimTypes.Role).Select(c => c.Value).Should().Equal("Admin", "Supplier");
            result.SecurityToken.ValidTo.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(5), TimeSpan.FromSeconds(30));
        }
    }
}
