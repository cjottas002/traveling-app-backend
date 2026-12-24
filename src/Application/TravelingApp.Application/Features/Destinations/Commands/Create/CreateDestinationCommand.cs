using System.Text.Json.Serialization;
using MediatR;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Interfaces;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Commands.Create
{
    public class CreateDestinationCommand : IRequest<FrameworkResponse<DestinationDto>>, IDestinationCommand
    {
        /// <summary>
        /// Identificador asignado por el cliente. Permite crear sin conexión y reintentar sin duplicar.
        /// Si no se envía, lo genera el servidor.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("imageUrl")]
        public string ImageUrl { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;
    }
}
