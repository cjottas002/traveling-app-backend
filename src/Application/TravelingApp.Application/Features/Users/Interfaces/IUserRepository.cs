using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Users.Interfaces
{
    public interface IUserRepository
    {
        Task<PagedResult<User>> ListAsync(FrameworkRequest page, CancellationToken cancellationToken);
    }
}
