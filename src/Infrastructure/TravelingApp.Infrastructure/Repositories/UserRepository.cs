using Microsoft.EntityFrameworkCore;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Application.Features.Users.Interfaces;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.Extensions;

namespace TravelingApp.Infrastructure.Repositories
{
    [ScopedService(typeof(IUserRepository))]
    public class UserRepository(TravelingAppDbContext dbContext) : IUserRepository
    {
        public async Task<PagedResult<User>> ListAsync(FrameworkRequest page, CancellationToken cancellationToken)
        {
            return await dbContext.Users.AsNoTracking().ToPagedResultAsync(page, cancellationToken);
        }
    }
}
