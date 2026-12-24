using Microsoft.EntityFrameworkCore;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Infrastructure.Extensions
{
    public static class PagedQueryExtensions
    {
        public static async Task<PagedResult<TEntity>> ToPagedResultAsync<TEntity>(this IQueryable<TEntity> query, FrameworkRequest page, CancellationToken cancellationToken) where TEntity : class
        {
            var total = await query.CountAsync(cancellationToken);

            var items = await query
                .Page(page.PageSize, page.PageIndex, page.OrderBy, page.OrderByAsc)
                .ToListAsync(cancellationToken);

            return new PagedResult<TEntity>(items, total);
        }
    }
}
