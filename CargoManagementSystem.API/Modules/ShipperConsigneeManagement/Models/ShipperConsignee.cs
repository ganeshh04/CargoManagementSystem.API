using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models
{
    public class ShipperConsignee
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        // ── Shipper ───────────────────────────────────────────────
        [Required]
        [StringLength(200)]
        public string ShipperName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ShipperAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ShipperPhone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(200)]
        public string ShipperEmail { get; set; } = string.Empty;

        // Shipper IATA Agent code (if applicable)
        [StringLength(10)]
        public string ShipperAgentCode { get; set; } = string.Empty;

        // ── Consignee ─────────────────────────────────────────────
        [Required]
        [StringLength(200)]
        public string ConsigneeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ConsigneeAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ConsigneePhone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(200)]
        public string ConsigneeEmail { get; set; } = string.Empty;

        // Notify party (optional — 3rd party to be notified on arrival)
        [StringLength(200)]
        public string NotifyParty { get; set; } = string.Empty;

        [StringLength(500)]
        public string NotifyPartyAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string NotifyPartyPhone { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
