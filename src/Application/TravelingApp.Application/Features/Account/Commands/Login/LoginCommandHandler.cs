using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TravelingApp.Application.Features.Account.Configuration;
using TravelingApp.Application.Features.Account.Dtos;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Account.Commands.Login
{
    public class LoginCommandHandler(UserManager<User> userManager, SignInManager<User> signInManager, IOptions<JwtOptions> jwtOptions) : IRequestHandler<LoginCommand, FrameworkResponse<LoginDto>>
    {
        private readonly JwtOptions _jwt = jwtOptions.Value;

        public async Task<FrameworkResponse<LoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByNameAsync(request.Username!);

            if (user == null)
            {
                return CreateRejection();
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password!, false);

            if (!result.Succeeded)
            {
                return CreateRejection();
            }

            var roles = await userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, roles);

            return new FrameworkResponse<LoginDto>
            {
                Data = new LoginDto { UserId = user.Id, Token = token, Role = roles.FirstOrDefault() },
                Count = 1
            };
        }

        /// <summary>La misma respuesta en todos los casos, para no revelar si el usuario existe.</summary>
        private static FrameworkResponse<LoginDto> CreateRejection()
        {
            return new FrameworkResponse<LoginDto>
            {
                Errors = [new ValidationResult("Usuario o contraseña incorrectos", [nameof(LoginCommand.Username), nameof(LoginCommand.Password)])]
            };
        }

        private string GenerateJwtToken(User user, IEnumerable<string> roles)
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
