using FluentValidation;
using TravelingApp.Application._Shared.Helpers;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application._Shared.Validators
{
    public abstract class FrameworkRequestValidator<TRequest> : AbstractValidator<TRequest> where TRequest : FrameworkRequest
    {
        private const int MaxPageSize = 100;

        /// <param name="sortableFields">Propiedades por las que se permite ordenar.</param>
        protected FrameworkRequestValidator(params string[] sortableFields)
        {
            RuleFor(x => x.PageIndex)
                .GreaterThanOrEqualTo(1)
                .WithMessage("La página debe ser mayor o igual que 1")
                .Must((request, pageIndex) => (pageIndex - 1L) * request.PageSize <= int.MaxValue)
                .WithMessage("La página es demasiado alta");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, MaxPageSize)
                .WithMessage($"El tamaño de página debe estar entre 1 y {MaxPageSize}");

            RuleFor(x => x.OrderBy)
                .Must(orderBy => SortFields.Split(orderBy).All(sortableFields.Contains))
                .WithMessage($"Solo se puede ordenar por: {string.Join(", ", sortableFields)}");
        }
    }
}
