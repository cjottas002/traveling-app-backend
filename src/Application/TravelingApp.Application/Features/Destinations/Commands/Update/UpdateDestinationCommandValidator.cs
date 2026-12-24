using FluentValidation;
using TravelingApp.Application.Features.Destinations.Validators;

namespace TravelingApp.Application.Features.Destinations.Commands.Update
{
    public class UpdateDestinationCommandValidator : DestinationCommandValidator<UpdateDestinationCommand>
    {
        public UpdateDestinationCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El identificador es obligatorio");
        }
    }
}
