using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.Warehouse.Models
{
    public class WarehouseCargo
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        public string StorageLocation { get; set; }
            = string.Empty;

        public bool IsScanned { get; set; }

        public bool IsDamaged { get; set; }

        public string DamageRemarks { get; set; }
            = string.Empty;

        public WarehouseStatus Status { get; set; }

        public DateTime CheckInTime { get; set; }
            = DateTime.UtcNow;
    }
}