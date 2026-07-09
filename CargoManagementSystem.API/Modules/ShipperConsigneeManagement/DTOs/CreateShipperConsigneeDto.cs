using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateShipperConsigneeDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        // Shipper
        [Required(ErrorMessage = "Shipper name is required")]
        [StringLength(200)]
        public string ShipperName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ShipperAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ShipperPhone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid shipper email")]
        [StringLength(200)]
        public string ShipperEmail { get; set; } = string.Empty;

        [StringLength(10)]
        public string? ShipperAgentCode { get; set; }

        // Consignee
        [Required(ErrorMessage = "Consignee name is required")]
        [StringLength(200)]
        public string ConsigneeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ConsigneeAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ConsigneePhone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid consignee email")]
        [StringLength(200)]
        public string ConsigneeEmail { get; set; } = string.Empty;

        // Notify Party (optional)
        public string? NotifyParty { get; set; }
        public string? NotifyPartyAddress { get; set; }
        public string? NotifyPartyPhone { get; set; }
    }

    public class UpdateShipperConsigneeDto
    {
        // Shipper updates
        [StringLength(200)]
        public string? ShipperName { get; set; }

        [StringLength(500)]
        public string? ShipperAddress { get; set; }

        [StringLength(20)]
        public string? ShipperPhone { get; set; }

        [EmailAddress]
        [StringLength(200)]
        public string? ShipperEmail { get; set; }

        // Consignee updates
        [StringLength(200)]
        public string? ConsigneeName { get; set; }

        [StringLength(500)]
        public string? ConsigneeAddress { get; set; }

        [StringLength(20)]
        public string? ConsigneePhone { get; set; }

        [EmailAddress]
        [StringLength(200)]
        public string? ConsigneeEmail { get; set; }

        // Notify Party updates
        public string? NotifyParty { get; set; }
        public string? NotifyPartyAddress { get; set; }
        public string? NotifyPartyPhone { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class ShipperConsigneeResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;

        // Shipper
        public string ShipperName { get; set; } = string.Empty;
        public string ShipperAddress { get; set; } = string.Empty;
        public string ShipperPhone { get; set; } = string.Empty;
        public string ShipperEmail { get; set; } = string.Empty;
        public string ShipperAgentCode { get; set; } = string.Empty;

        // Consignee
        public string ConsigneeName { get; set; } = string.Empty;
        public string ConsigneeAddress { get; set; } = string.Empty;
        public string ConsigneePhone { get; set; } = string.Empty;
        public string ConsigneeEmail { get; set; } = string.Empty;

        // Notify Party
        public string NotifyParty { get; set; } = string.Empty;
        public string NotifyPartyAddress { get; set; } = string.Empty;
        public string NotifyPartyPhone { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public static ShipperConsigneeResponseDto From(ShipperConsignee s) => new()
        {
            Id = s.Id,
            BookingId = s.BookingId,
            AWBNumber = s.Booking?.AWBNumber ?? string.Empty,
            ShipperName = s.ShipperName,
            ShipperAddress = s.ShipperAddress,
            ShipperPhone = s.ShipperPhone,
            ShipperEmail = s.ShipperEmail,
            ShipperAgentCode = s.ShipperAgentCode,
            ConsigneeName = s.ConsigneeName,
            ConsigneeAddress = s.ConsigneeAddress,
            ConsigneePhone = s.ConsigneePhone,
            ConsigneeEmail = s.ConsigneeEmail,
            NotifyParty = s.NotifyParty,
            NotifyPartyAddress = s.NotifyPartyAddress,
            NotifyPartyPhone = s.NotifyPartyPhone,
            CreatedAt = s.CreatedAt
        };
    }
}
