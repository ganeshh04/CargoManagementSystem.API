using CargoManagementSystem.API.Modules.PricingManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.PricingManagement.DTOs
{
    public class PricingDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Range(0.01, 99999, ErrorMessage = "Rate per kg must be greater than 0")]
        public decimal RatePerKg { get; set; } = 15;

        // Fuel surcharge percentage e.g. 16.67
        [Range(0, 100, ErrorMessage = "Fuel percentage must be between 0 and 100")]
        public decimal FuelPercentage { get; set; } = 16.67m;

        // Tax percentage e.g. 6 (Malaysian SST)
        [Range(0, 100, ErrorMessage = "Tax percentage must be between 0 and 100")]
        public decimal TaxPercentage { get; set; } = 6;

        // Security charge percentage e.g. 5
        [Range(0, 100)]
        public decimal SecurityPercentage { get; set; } = 5;

        // Currency e.g. USD, MYR
        [StringLength(3)]
        public string Currency { get; set; } = "USD";
    }

    public class RecalculatePricingDto
    {
        [Range(0.01, 99999)]
        public decimal? RatePerKg { get; set; }

        [Range(0, 100)]
        public decimal? FuelPercentage { get; set; }

        [Range(0, 100)]
        public decimal? TaxPercentage { get; set; }

        [Range(0, 100)]
        public decimal? SecurityPercentage { get; set; }

        [StringLength(3)]
        public string? Currency { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class PricingResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Weight { get; set; }

        // Charges breakdown
        public decimal RatePerKg { get; set; }
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal FuelPercentage { get; set; }
        public decimal SecurityCharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public static PricingResponseDto From(Pricing p) => new()
        {
            Id = p.Id,
            BookingId = p.BookingId,
            AWBNumber = p.Booking?.AWBNumber ?? string.Empty,
            CustomerName = p.Booking?.CustomerName ?? string.Empty,
            Weight = p.Booking?.Weight ?? 0,
            RatePerKg = p.RatePerKg,
            WeightCharge = p.WeightCharge,
            FuelSurcharge = p.FuelSurcharge,
            FuelPercentage = p.FuelPercentage,
            SecurityCharge = p.SecurityCharge,
            Tax = p.Tax,
            TaxPercentage = p.TaxPercentage,
            TotalAmount = p.TotalAmount,
            Currency = p.Currency,
            CreatedAt = p.CreatedAt
        };

        public class PricingQuoteDto
        {
            public decimal Weight { get; set; }
            public decimal RatePerKg { get; set; }
            public decimal WeightCharge { get; set; }
            public decimal FuelSurcharge { get; set; }
            public decimal SecurityCharge { get; set; }
            public decimal Tax { get; set; }
            public decimal TotalAmount { get; set; }
            public string Currency { get; set; } = string.Empty;
            public string Breakdown { get; set; } = string.Empty;
        }
    }
}