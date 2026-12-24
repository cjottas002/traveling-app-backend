using AutoMapper;
using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Interfaces;
using TravelingApp.Application._Shared.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Destinations.Commands.Create
{
    public class CreateDestinationCommandHandler(IDestinationRepository destinationRepository, IMapper mapper, ICurrentUser currentUser) : IRequestHandler<CreateDestinationCommand, FrameworkResponse<DestinationDto>>
    {
        public async Task<FrameworkResponse<DestinationDto>> Handle(CreateDestinationCommand request, CancellationToken cancellationToken)
        {
            var id = request.Id is { } requestId && requestId != Guid.Empty ? requestId : Guid.NewGuid();

            var existing = await destinationRepository.GetByIdAsync(id, cancellationToken);
            if (existing != null) return CreateResponse(existing);

            var destination = new Destination
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Country = request.Country,
                ImageUrl = request.ImageUrl,
                Category = request.Category,
                CreatedBy = currentUser.Id ?? ""
            };

            destinationRepository.Add(destination);
            await destinationRepository.SaveChangesAsync(cancellationToken);

            return CreateResponse(destination);
        }

        private FrameworkResponse<DestinationDto> CreateResponse(Destination destination)
        {
            return new FrameworkResponse<DestinationDto>
            {
                Data = mapper.Map<DestinationDto>(destination),
                Count = 1
            };
        }
    }
}
