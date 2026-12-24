using System.Security.Claims;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application._Shared.Interfaces;

namespace TravelingApp.Api.Services
{
    [ScopedService(typeof(ICurrentUser))]
    public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
    {
        public string? Id => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
