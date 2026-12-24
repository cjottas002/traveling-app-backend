using System.Text.Json.Serialization;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.Application.Features.Account.Dtos
{
    public class RegisterDto : ResponseDto
    {
        [JsonPropertyName("isRegistered")]
        public bool IsRegistered { get; set; }
    }
}
