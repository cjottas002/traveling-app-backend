using System.Security.Claims;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using TravelingApp.Application.Abstractions;
using TravelingApp.Application.Features.Destinations.Models;
using TravelingApp.Application.Models;
using TravelingApp.Domain.Entities;

namespace TravelingApp.Application.Features.Destinations.Commands.Create
{
    public class CreateDestinationCommandHandler(
        IAppDbContext dbContext,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
        : IRequestHandler<CreateDestinationCommand, FrameworkResponse<DestinationDto>>
    {
        public async Task<FrameworkResponse<DestinationDto>> Handle(CreateDestinationCommand request, CancellationToken cancellationToken)
        {
            var id = request.Id is { } requestId && requestId != Guid.Empty ? requestId : Guid.NewGuid();

            var existing = await dbContext.Destinations
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

            if (existing != null) return CreateResponse(existing);

            var userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            var destination = new Destination
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Country = request.Country,
                ImageUrl = request.ImageUrl,
                Category = request.Category,
                CreatedBy = userId
            };

            dbContext.Destinations.Add(destination);
            await dbContext.SaveChangesAsync(cancellationToken);

            return CreateResponse(destination);
        }

        private FrameworkResponse<DestinationDto> CreateResponse(Destination destination) =>
            new()
            {
                Data = mapper.Map<DestinationDto>(destination),
                Count = 1
            };
    }
}
