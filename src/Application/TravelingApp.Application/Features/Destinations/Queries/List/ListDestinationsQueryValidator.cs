using TravelingApp.Application._Shared.Validators;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Destinations.Queries.List
{
    public class ListDestinationsQueryValidator() : FrameworkRequestValidator<ListDestinationsQuery>(
        nameof(Destination.Id),
        nameof(Destination.Name),
        nameof(Destination.Country),
        nameof(Destination.Category),
        nameof(Destination.CreatedAt),
        nameof(Destination.UpdatedAt));
}
