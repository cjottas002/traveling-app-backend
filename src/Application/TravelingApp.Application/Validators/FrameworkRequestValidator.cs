using FluentValidation;
using TravelingApp.Application.Models;

namespace TravelingApp.Application.Validators
{
    public abstract class FrameworkRequestValidator<TRequest> : AbstractValidator<TRequest>
        where TRequest : FrameworkRequest
    {
        protected FrameworkRequestValidator()
        {
            RuleFor(x => x.PageIndex)
                .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual que 1");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("El tamaño de página debe ser mayor o igual que 1");
        }
    }
}
