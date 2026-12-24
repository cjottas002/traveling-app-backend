using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Account.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user, IEnumerable<string> roles);
    }
}
