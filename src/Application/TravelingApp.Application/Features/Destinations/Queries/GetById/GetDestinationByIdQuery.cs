using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Queries.GetById
{
    public class GetDestinationByIdQuery : IRequest<FrameworkResponse<DestinationDto>>
    {
        public Guid Id { get; set; }
    }
}
