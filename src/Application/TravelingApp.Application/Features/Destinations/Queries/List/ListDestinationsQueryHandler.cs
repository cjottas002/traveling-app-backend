using AutoMapper;
using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Interfaces;

namespace TravelingApp.Application.Features.Destinations.Queries.List
{
    public class ListDestinationsQueryHandler(IDestinationRepository destinationRepository, IMapper mapper) : IRequestHandler<ListDestinationsQuery, DestinationResponse>
    {
        public async Task<DestinationResponse> Handle(ListDestinationsQuery request, CancellationToken cancellationToken)
        {
            var destinations = await destinationRepository.ListAsync(request, request.Category, cancellationToken);

            return new DestinationResponse
            {
                Data = mapper.Map<List<DestinationDto>>(destinations.Items),
                Count = destinations.Total
            };
        }
    }
}
