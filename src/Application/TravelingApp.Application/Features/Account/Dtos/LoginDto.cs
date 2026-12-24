using System.Text.Json.Serialization;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Account.Dtos
{
    public class LoginDto : ResponseDto
    {
        [JsonPropertyName("userId")]
        public string? UserId { get; set; }

        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }
    }
}
