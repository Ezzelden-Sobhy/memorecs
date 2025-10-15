using Domain.Models;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Application.ViewModels
{
    public class TokenApiViewModel
    {
        [JsonPropertyName("ticketMXAccessToken")]
        public string? AccessTokenTicketMX { get; set; }
        [JsonPropertyName("ticketMXRefreshToken")]
        public string? RefreshTokenTicketMX { get; set; }
        public string? BlvdAccessToken { get; set; }
        public string? BlvdRefreshToken { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? FullName { get; set; }
        public string? Picture { get; set; }
        public Gender? Gender { get; set; }
        public string? Language { get; set; }
        public string? Id { get; set; }
        [JsonIgnore]
        public UserType UserType { get; set; }

        [DefaultValue(false)]
        public bool NotificationEnabled { get; set; }

        public bool MobileVerified { get; set; }
        public bool EnableOTP { get; set; }

        [JsonIgnore]
        public bool Active { get; set; }

    }
}
