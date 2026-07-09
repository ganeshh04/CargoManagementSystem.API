using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models
{
    public class CargoAcceptance
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        public AcceptanceStatus Status { get; set; } = AcceptanceStatus.Pending;

        public decimal ActualWeight { get; set; }

        public int ActualPieces { get; set; }

        // Cargo condition on acceptance
        public string? Condition { get; set; }

        public string? RejectionReason { get; set; }

        // Staff who accepted
        public string AcceptedBy { get; set; } = string.Empty;

        public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;
    }
}
