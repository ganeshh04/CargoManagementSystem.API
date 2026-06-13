using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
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

        // Actual weight measured at acceptance (may differ from booking weight)
        public decimal ActualWeight { get; set; }

        public int ActualPieces { get; set; }

        // IATA acceptance checklist
        public bool SecurityChecked { get; set; } = false;

        public bool CargoScreened { get; set; } = false;

        public bool DangerousGoodsValidated { get; set; } = false;

        public bool PackagingVerified { get; set; } = false;

        public bool DocumentationVerified { get; set; } = false;

        // Cargo condition on acceptance e.g. "Good", "Damaged"
        [StringLength(100)]
        public string? Condition { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        // Staff who accepted/rejected
        [StringLength(200)]
        public string AcceptedBy { get; set; } = string.Empty;

        // Location where cargo was accepted e.g. "KUL Cargo Terminal"
        [StringLength(200)]
        public string AcceptanceLocation { get; set; } = string.Empty;

        public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;
    }
}
