using System.Text.Json.Serialization;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Destinations.Dtos
{
    public class DestinationResponse : FrameworkResponse<DestinationDto>
    {
        [JsonPropertyName("data")]
        public new List<DestinationDto> Data { get; set; } = [];
    }
}
