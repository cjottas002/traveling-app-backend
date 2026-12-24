using AutoMapper;
using MediatR;
using TravelingApp.Application.Features.Users.Dtos;
using TravelingApp.Application.Features.Users.Interfaces;

namespace TravelingApp.Application.Features.Users.Queries.ListUsers
{
    public class ListUsersQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<ListUsersQuery, UserResponse>
    {
        public async Task<UserResponse> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await userRepository.ListAsync(request, cancellationToken);

            return new UserResponse
            {
                Data = mapper.Map<List<UserDto>>(users.Items),
                Count = users.Total
            };
        }
    }
}
