using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Models
{
    public class DangerousGood
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // UN number e.g. UN1234
        public string UNNumber { get; set; } = string.Empty;

        public string ProperShippingName { get; set; } = string.Empty;

        public DGClassification Classification { get; set; }

        // Packing group I / II / III
        public string PackingGroup { get; set; } = string.Empty;

        public decimal NetQuantity { get; set; }

        public string PackageType { get; set; } = string.Empty;

        // IATA DG Declaration signed
        public bool DeclarationSigned { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
