using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.Warehouse.Models
{
    public class WarehouseCargo
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // Bay/Shelf/Location e.g. "Bay A-12"
        [StringLength(100)]
        public string StorageLocation { get; set; } = string.Empty;

        public WarehouseStatus Status { get; set; } = WarehouseStatus.CheckedIn;

        public decimal Weight { get; set; }

        public int Pieces { get; set; }

        public bool IsScanned { get; set; } = false;

        public bool IsDamaged { get; set; } = false;

        [StringLength(500)]
        public string? DamageDescription { get; set; }

        [StringLength(500)]
        public string? DamageRemarks { get; set; }

        // Staff who checked in
        [StringLength(200)]
        public string CheckedInBy { get; set; } = string.Empty;

        public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

        public DateTime? ScannedAt { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public DateTime? ReleaseTime { get; set; }
    }
}
