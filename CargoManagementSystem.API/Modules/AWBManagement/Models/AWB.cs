using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.AWBManagement.Models
{
    public class AWB
    {
        public int Id { get; set; }

        // KargIQ Airlines prefix: 232
        [StringLength(20)]
        public string AWBNumber { get; set; } = string.Empty;

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // ── Shipper ───────────────────────────────────────────────
        [StringLength(200)]
        public string ShipperName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ShipperAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ShipperPhone { get; set; } = string.Empty;

        // ── Consignee ─────────────────────────────────────────────
        [StringLength(200)]
        public string ConsigneeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ConsigneeAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ConsigneePhone { get; set; } = string.Empty;

        // ── Cargo Details ─────────────────────────────────────────
        [StringLength(3)]
        public string Origin { get; set; } = string.Empty;

        [StringLength(3)]
        public string Destination { get; set; } = string.Empty;

        public decimal Weight { get; set; }

        public int Pieces { get; set; } = 1;

        [StringLength(500)]
        public string? CargoDescription { get; set; }

        [StringLength(10)]
        public string? FlightNumber { get; set; }

        // ── Charges ───────────────────────────────────────────────
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal SecurityCharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalCharges { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        // ── Status ────────────────────────────────────────────────
        public AWBStatus Status { get; set; } = AWBStatus.Issued;

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedTime { get; set; } = DateTime.UtcNow;
    }
}
