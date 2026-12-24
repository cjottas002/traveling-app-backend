using MediatR;
using TravelingApp.Application.Features.Users.Dtos;
using TravelingApp.Application._Shared.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Users.Queries.ListUsers
{
    public class ListUsersQuery : FrameworkRequest, IRequest<UserResponse>, ICacheableQuery
    {
        string ICacheableQuery.CacheKey => $"Users:page={PageIndex}:size={PageSize}:sort={OrderBy}:{(OrderByAsc ? "asc" : "desc")}";
        double? ICacheableQuery.SlidingExpirationMinutes => 5;
        double? ICacheableQuery.AbsoluteExpirationMinutes => 10;
    }
}
