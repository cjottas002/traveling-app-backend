using FluentValidation;
using TravelingApp.Application.Features.Destinations.Interfaces;

namespace TravelingApp.Application.Features.Destinations.Validators
{
    /// <summary>Reglas comunes a la creación y la edición de destinos.</summary>
    public abstract class DestinationCommandValidator<TCommand> : AbstractValidator<TCommand>
        where TCommand : IDestinationCommand
    {
        private static readonly string[] ValidCategories = ["beach", "mountain", "city", "nature"];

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
                .Must(c => ValidCategories.Contains(c.ToLowerInvariant()))
                .WithMessage("Categoría debe ser: beach, mountain, city o nature");

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.ImageUrl)
                .MaximumLength(500);
        }
    }
}
