using Microsoft.EntityFrameworkCore;
using TravelingApp.Application._Shared.Helpers;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Infrastructure.Extensions
{
    public static class PagedQueryExtensions
    {
        private const string IdField = "Id";

        public static async Task<PagedResult<TEntity>> ToPagedResultAsync<TEntity>(this IQueryable<TEntity> query, FrameworkRequest page, CancellationToken cancellationToken) where TEntity : class
        {
            var total = await query.CountAsync(cancellationToken);

            var items = await query
                .Page(page.PageSize, page.PageIndex, WithIdAsLastField(page.OrderBy), page.OrderByAsc)
                .ToListAsync(cancellationToken);

            return new PagedResult<TEntity>(items, total);
        }

        /// <summary>Sin un campo único que desempate, un mismo elemento puede salir en dos páginas o en ninguna.</summary>
        private static string WithIdAsLastField(string? orderBy)
        {
            var fields = SortFields.Split(orderBy);
            return string.Join(',', fields.Contains(IdField) ? fields : [.. fields, IdField]);
        }
    }
}
