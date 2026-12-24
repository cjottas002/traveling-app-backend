using System.ComponentModel.DataAnnotations;
using MediatR;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Commands.Delete
{
    public class DeleteDestinationCommandHandler(IDestinationRepository destinationRepository) : IRequestHandler<DeleteDestinationCommand, FrameworkResponse<ResponseDto>>
    {
        public async Task<FrameworkResponse<ResponseDto>> Handle(DeleteDestinationCommand request, CancellationToken cancellationToken)
        {
            var destination = await destinationRepository.GetByIdAsync(request.Id, cancellationToken);

            if (destination == null)
            {
                return new FrameworkResponse<ResponseDto>
                {
                    Errors = [new ValidationResult("Destino no encontrado", [nameof(request.Id)])]
                };
            }

            destinationRepository.Remove(destination);
            await destinationRepository.SaveChangesAsync(cancellationToken);

            return new FrameworkResponse<ResponseDto>
            {
                Count = 1
            };
        }
    }
}
