namespace TravelingApp.Application._Shared.Models
{
    /// <summary>Elementos de una página y total de elementos sin paginar.</summary>
    public record PagedResult<TEntity>(IReadOnlyList<TEntity> Items, int Total);
}
