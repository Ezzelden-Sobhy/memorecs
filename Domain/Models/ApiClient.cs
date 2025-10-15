using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Domain.Models
{
    public class ApiClient :  EntityBase<int>
    {
        [Display(Name = "Name")]
        [Required]
        public string Name { get; set; }

        [Display(Name = "API Type")]
        public string? APIType { get; set; }

        [Display(Name = "Client")]
        [Required]
        public string Client { get; set; }

        [Display(Name = "Client Id")]
        public string? ClientId { get; set; }

        [Display(Name = "Client Token")]
        public string? ClientToken { get; set; }

        [Display(Name = "Active")]
        public bool Active { get; set; }

        [Display(Name = "Full Access")]
        public bool FullAccess { get; set; }

        [Display(Name = "Sliding Expiration")]
        public bool SlidingExpiration { get; set; }

        [Display(Name = "AT Expiry/M")]
        public int AccessTokenExpiry { get; set; }

        [Display(Name = "RT Expiry/D")]
        public int RefreshTokenExpiry { get; set; }

    }
    
    public class ApiClientVM 
    {
        public int  Id { get; set; }
        public string Name { get; set; }

        public string? APIType { get; set; }

        public string Client { get; set; }

        public string? ClientId { get; set; }

        public string? ClientToken { get; set; }

        public bool Active { get; set; }

        public bool FullAccess { get; set; }

        public bool SlidingExpiration { get; set; }

        public int AccessTokenExpiry { get; set; }

        public int RefreshTokenExpiry { get; set; }

    }
}
