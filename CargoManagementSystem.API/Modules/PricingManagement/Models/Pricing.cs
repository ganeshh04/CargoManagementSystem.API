using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.PricingManagement.Models
{
    public class Pricing
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // ✅ Added BaseRate (used in BookingService)
        public decimal BaseRate { get; set; }

        // ₹ or $ per KG
        public decimal RatePerKg { get; set; }

        public decimal WeightCharge { get; set; }

        public decimal FuelSurcharge { get; set; }

        // ✅ Added SecurityCharge (used in BookingService)
        public decimal SecurityCharge { get; set; }

        public decimal Tax { get; set; }

        public decimal TotalAmount { get; set; }

        // ✅ Added Currency (USD/PKR)
        public string Currency { get; set; } = "USD";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Keep for backward compat
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
