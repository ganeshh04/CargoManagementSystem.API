using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.PricingManagement.Models
{
    public class Pricing
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        // ₹ per KG
        public decimal RatePerKg { get; set; }

        public decimal WeightCharge { get; set; }

        public decimal FuelSurcharge { get; set; }

        public decimal Tax { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;


    }
}