using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CargoManagementSystem.API.Modules.PublicCapacity.DTOs
{
    public class PublicQuoteRequestDto
    {
        [Required]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Origin must be a 3-letter IATA code.")]
        public string Origin { get; set; } = string.Empty;
        [Required]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Destination must be a 3-letter IATA code.")]
        public string Destination { get; set; } = string.Empty;
        [Required]
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Weight must be greater than 0.")]
        public decimal WeightKg { get; set; } 

    }

    public class PublicQuoteResponseDto
    {
        public string Origin { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;
        public decimal WeightKg { get; set; } 
        public decimal BaseRatePerKg { get; set; } 
        public decimal WeightCharge { get; set; }  
        public decimal FuelSurcharge { get; set; }
        public decimal SecurityCharge { get; set; }

        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public string QuotedAt { get; set; } = string.Empty;
    }
       


    
}
