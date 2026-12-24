using TravelingApp.Application.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Destinations.Interfaces
{
    public interface IDestinationRepository
    {
        Task<Destination?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<PagedResult<Destination>> ListAsync(FrameworkRequest page, string? category, CancellationToken cancellationToken);
        void Add(Destination destination);
        void Remove(Destination destination);

        /// <summary>Guarda las altas, las bajas y los cambios hechos en los destinos obtenidos con <see cref="GetByIdAsync"/>.</summary>
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
