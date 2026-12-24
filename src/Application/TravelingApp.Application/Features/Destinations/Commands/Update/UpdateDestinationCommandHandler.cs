using System.ComponentModel.DataAnnotations;
using AutoMapper;
using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Commands.Update
{
    public class UpdateDestinationCommandHandler(IDestinationRepository destinationRepository, IMapper mapper) : IRequestHandler<UpdateDestinationCommand, FrameworkResponse<DestinationDto>>
    {
        public async Task<FrameworkResponse<DestinationDto>> Handle(UpdateDestinationCommand request, CancellationToken cancellationToken)
        {
            var destination = await destinationRepository.GetByIdAsync(request.Id, cancellationToken);

            if (destination == null)
            {
                return new FrameworkResponse<DestinationDto>
                {
                    Errors = [new ValidationResult("Destino no encontrado", [nameof(request.Id)])]
                };
            }

            destination.Name = request.Name;
            destination.Description = request.Description;
            destination.Country = request.Country;
            destination.ImageUrl = request.ImageUrl;
            destination.Category = request.Category;

            await destinationRepository.SaveChangesAsync(cancellationToken);

            return new FrameworkResponse<DestinationDto>
            {
                Data = mapper.Map<DestinationDto>(destination),
                Count = 1
            };
        }
    }
}
