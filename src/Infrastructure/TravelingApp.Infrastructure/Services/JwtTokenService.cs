using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application.Features.Account.Interfaces;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Configuration;

namespace TravelingApp.Infrastructure.Services
{
    [ScopedService(typeof(ITokenService))]
    public class JwtTokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        private readonly JwtOptions _jwt = jwtOptions.Value;

        public string CreateToken(User user, IEnumerable<string> roles)
        {
            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
                [JwtRegisteredClaimNames.Name] = user.UserName ?? "",
                [JwtRegisteredClaimNames.Email] = user.Email ?? "",
                [ClaimTypes.NameIdentifier] = user.Id
            };

            claims[ClaimTypes.Role] = roles.ToList();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key!));
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwt.Issuer,
                Audience = _jwt.Audience,
                Expires = DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                Claims = claims
            };

            var handler = new JsonWebTokenHandler();
            return handler.CreateToken(descriptor);
        }
    }
}
