using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.Bookings.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string AWBNumber { get; set; } = string.Empty;

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string Origin { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;

        public decimal Weight { get; set; }

        public int Pieces { get; set; } = 1;

        public string? CargoType { get; set; }

        public string? Description { get; set; }

        public decimal ShippingCost { get; set; }

        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        // Created by logged-in user
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public int? FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight? Flight { get; set; }

        public int? ULDId { get; set; }

        [ForeignKey(nameof(ULDId))]
        public ULD? ULD { get; set; }

        public int? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        public Pricing? Pricing { get; set; }

        // Optimistic concurrency token
        // Postgres xmin is a built-in system column — no migration needed
        // EF Core uses this to detect concurrent modifications
        public uint RowVersion { get; set; }
    }
}
