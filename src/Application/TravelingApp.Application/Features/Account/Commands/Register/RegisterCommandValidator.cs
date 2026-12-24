using FluentValidation;
using TravelingApp.Domain.Constants;

namespace TravelingApp.Application.Features.Account.Commands.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator() 
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .WithMessage("El nombre de usuario es obligatorio")
                .Matches("^[a-zA-Z0-9._@+-]*$")
                .WithMessage("El nombre de usuario solo admite letras sin acentos, números y los símbolos . _ @ + -");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("La contraseña es obligatoria")
                .MinimumLength(PasswordPolicy.MinimumLength)
                .WithMessage($"La contraseña debe tener al menos {PasswordPolicy.MinimumLength} caracteres")
                .Matches("[A-Z]")
                .WithMessage("La contraseña debe tener al menos una mayúscula")
                .Matches("[a-z]")
                .WithMessage("La contraseña debe tener al menos una minúscula")
                .Matches("[0-9]")
                .WithMessage("La contraseña debe tener al menos un número");
        }
    }
}
