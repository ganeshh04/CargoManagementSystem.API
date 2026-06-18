using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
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
        [Required]
        [StringLength(10)]
        public string UNNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string ProperShippingName { get; set; } = string.Empty;

        public DGClassification Classification { get; set; }

        // Packing group I / II / III
        [StringLength(5)]
        public string PackingGroup { get; set; } = string.Empty;

        public decimal NetQuantity { get; set; }

        [StringLength(100)]
        public string PackageType { get; set; } = string.Empty;

        // IATA-required handling instructions
        [StringLength(500)]
        public string PackagingInstruction { get; set; } = string.Empty;

        // Special handling restrictions e.g. "Cargo aircraft only"
        [StringLength(500)]
        public string Restrictions { get; set; } = string.Empty;

        // Whether this UN number passed validation against restricted list
        public bool Approved { get; set; } = false;

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        // IATA DG Declaration signed
        public bool DeclarationSigned { get; set; } = false;

        [StringLength(200)]
        public string? ApprovedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
