using System.ComponentModel.DataAnnotations;
using AutoMapper;
using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Queries.GetById
{
    public class GetDestinationByIdQueryHandler(IDestinationRepository destinationRepository, IMapper mapper) : IRequestHandler<GetDestinationByIdQuery, FrameworkResponse<DestinationDto>>
    {
        public async Task<FrameworkResponse<DestinationDto>> Handle(GetDestinationByIdQuery request, CancellationToken cancellationToken)
        {
            var destination = await destinationRepository.GetByIdAsync(request.Id, cancellationToken);

            if (destination == null)
            {
                return new FrameworkResponse<DestinationDto>
                {
                    Errors = [new ValidationResult("Destino no encontrado", [nameof(request.Id)])]
                };
            }

            return new FrameworkResponse<DestinationDto>
            {
                Data = mapper.Map<DestinationDto>(destination),
                Count = 1
            };
        }
    }
}
