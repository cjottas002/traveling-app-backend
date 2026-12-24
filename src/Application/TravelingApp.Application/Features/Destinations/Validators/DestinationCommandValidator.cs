using FluentValidation;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Domain.Constants;

namespace TravelingApp.Application.Features.Destinations.Validators
{
    /// <summary>Reglas comunes a la creación y la edición de destinos.</summary>
    public abstract class DestinationCommandValidator<TCommand> : AbstractValidator<TCommand>
        where TCommand : IDestinationCommand
    {
        protected DestinationCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("El nombre es obligatorio")
                .MaximumLength(200);

            RuleFor(x => x.Country)
                .NotEmpty()
                .WithMessage("El país es obligatorio")
                .MaximumLength(100);

            RuleFor(x => x.Category)
                .NotEmpty()
                .WithMessage("La categoría es obligatoria")
                .Must(c => DestinationCategories.All.Contains(c.ToLowerInvariant()))
                .WithMessage($"Categoría debe ser: {string.Join(", ", DestinationCategories.All)}");

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.ImageUrl)
                .MaximumLength(500);
        }
    }
}
