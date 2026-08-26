using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CargoManagementSystem.API.Modules.PricingManagement.Models
{
    public class Pricing
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        [JsonIgnore]
        public Booking Booking { get; set; } = null!;

        // Base rate per kg
        public decimal BaseRate { get; set; }

        // Rate per kg applied
        public decimal RatePerKg { get; set; }

        // Weight × RatePerKg
        public decimal WeightCharge { get; set; }

        // Fuel surcharge amount
        public decimal FuelSurcharge { get; set; }

        // Fuel surcharge percentage applied
        public decimal FuelPercentage { get; set; }

        // Security charge
        public decimal SecurityCharge { get; set; }

        // Tax amount
        public decimal Tax { get; set; }

        // Tax percentage applied
        public decimal TaxPercentage { get; set; }

        // Final total
        public decimal TotalAmount { get; set; }

        // Currency e.g. USD, MYR
        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        // Who calculated this
        public string? CalculatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Keep for backward compatibility
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
