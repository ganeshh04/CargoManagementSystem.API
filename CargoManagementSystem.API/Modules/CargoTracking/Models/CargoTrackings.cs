using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.CargoTracking.Models
{
    public class CargoTrackings
    {
        public int Id { get; set; }

        // Denormalized for fast public lookup
        [StringLength(20)]
        public string AWBNumber { get; set; } = string.Empty;

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        public TrackingStatus Status { get; set; } = TrackingStatus.Received;

        // Where the cargo is physically e.g. "KUL Cargo Terminal", "In Flight MH-001"
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        // IATA airport code of the location
        [StringLength(3)]
        public string LocationCode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Remarks { get; set; }

        // Staff who recorded this event
        [StringLength(200)]
        public string UpdatedBy { get; set; } = string.Empty;

        // When this tracking event actually happened
        public DateTime EventTime { get; set; } = DateTime.UtcNow;

        // When the record was created
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
