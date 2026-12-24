using FluentValidation;
using TravelingApp.Application.Extensions;
using TravelingApp.Application.Models;

namespace TravelingApp.Application.Validators
{
    public abstract class FrameworkRequestValidator<TRequest> : AbstractValidator<TRequest> where TRequest : FrameworkRequest
    {
        /// <param name="sortableFields">Propiedades por las que se permite ordenar.</param>
        protected FrameworkRequestValidator(params string[] sortableFields)
        {
            RuleFor(x => x.PageIndex)
                .GreaterThanOrEqualTo(1)
                .WithMessage("La página debe ser mayor o igual que 1");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1)
                .WithMessage("El tamaño de página debe ser mayor o igual que 1");

            RuleFor(x => x.OrderBy)
                .Must(orderBy => QueryExtensions.SplitFields(orderBy).All(sortableFields.Contains))
                .WithMessage($"Solo se puede ordenar por: {string.Join(", ", sortableFields)}");
        }
    }
}
