using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TravelingApp.Application.Features.Account.Dtos;
using TravelingApp.Application.Features.Account.Interfaces;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Account.Commands.Login
{
    public class LoginCommandHandler(UserManager<User> userManager, ITokenService tokenService) : IRequestHandler<LoginCommand, FrameworkResponse<LoginDto>>
    {
        public async Task<FrameworkResponse<LoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByNameAsync(request.Username!);

            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password!))
            {
                return CreateRejection();
            }

            var roles = await userManager.GetRolesAsync(user);

            return new FrameworkResponse<LoginDto>
            {
                Data = new LoginDto { UserId = user.Id, Token = tokenService.CreateToken(user, roles), Role = roles.FirstOrDefault() },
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
    }
}
