using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application._Shared.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Queries.List
{
    public class ListDestinationsQuery : FrameworkRequest, IRequest<DestinationResponse>, ICacheableQuery
    {
        public string? Category { get; set; }

        string ICacheableQuery.CacheKey => $"Destinations:page={PageIndex}:size={PageSize}:sort={OrderBy}:{(OrderByAsc ? "asc" : "desc")}:cat={Category ?? "all"}";
        double? ICacheableQuery.SlidingExpirationMinutes => 5;
        double? ICacheableQuery.AbsoluteExpirationMinutes => 10;
    }
}
