using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.Warehouse.Models
{
    public class WarehouseCargo
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // Bay/Shelf/Location in warehouse
        public string StorageLocation { get; set; } = string.Empty;

        public WarehouseStatus Status { get; set; } = WarehouseStatus.CheckedIn;

        public decimal Weight { get; set; }

        public int Pieces { get; set; }

        public bool IsDamaged { get; set; } = false;

        public string? DamageDescription { get; set; }

        public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

        public DateTime? CheckOutTime { get; set; }

        // Staff who checked in
        public string CheckedInBy { get; set; } = string.Empty;
    }
}
