using TravelingApp.Application.Validators;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Users.Queries.ListUsers
{
    public class ListUsersQueryValidator() : FrameworkRequestValidator<ListUsersQuery>(
        nameof(User.Id),
        nameof(User.UserName),
        nameof(User.Email),
        nameof(User.UpdatedAt));
}
