using Microsoft.EntityFrameworkCore;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Extensions;

namespace TravelingApp.Infrastructure.Repositories
{
    [ScopedService(typeof(IDestinationRepository))]
    public class DestinationRepository(TravelingAppDbContext dbContext) : IDestinationRepository
    {
        public async Task<Destination?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Destinations.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<PagedResult<Destination>> ListAsync(FrameworkRequest page, string? category, CancellationToken cancellationToken)
        {
            var destinations = FilterByCategory(dbContext.Destinations.AsNoTracking(), category);
            return await destinations.ToPagedResultAsync(page, cancellationToken);
        }

        public void Add(Destination destination)
        {
            dbContext.Destinations.Add(destination);
        }

        public void Remove(Destination destination)
        {
            dbContext.Destinations.Remove(destination);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static IQueryable<Destination> FilterByCategory(IQueryable<Destination> destinations, string? category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return destinations;

            var normalizedCategory = category.ToLowerInvariant();

            // Entity Framework no traduce a SQL las comparaciones con StringComparison ni ToLowerInvariant.
            return destinations.Where(d => d.Category.ToLower() == normalizedCategory);
        }
    }
}
