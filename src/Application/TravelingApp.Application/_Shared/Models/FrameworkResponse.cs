using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TravelingApp.Application._Shared.Models
{
    public class FrameworkResponse<TResponseDto> where TResponseDto : ResponseDto
    {
        [JsonPropertyName("data")]
        public TResponseDto? Data { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("errors")]
        public IEnumerable<ValidationResult>? Errors { get; set; } = [];

        [JsonPropertyName("success")]
        public bool Success => Errors == null || !Errors.Any();
    }
}
