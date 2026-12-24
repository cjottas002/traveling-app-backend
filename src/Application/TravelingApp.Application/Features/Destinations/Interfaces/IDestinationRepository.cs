using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Destinations.Interfaces
{
    public interface IDestinationRepository
    {
        Task<Destination?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<PagedResult<Destination>> ListAsync(FrameworkRequest page, string? category, CancellationToken cancellationToken);
        void Add(Destination destination);
        void Remove(Destination destination);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
