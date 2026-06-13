using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.AWBManagement.Models;

namespace CargoManagementSystem.API.Modules.AWBManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateAWBDto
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

        // Consignee
        [Required(ErrorMessage = "Consignee name is required")]
        [StringLength(200)]
        public string ConsigneeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ConsigneeAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string ConsigneePhone { get; set; } = string.Empty;
    }

    public class UpdateAWBStatusDto
    {
        [Required]
        public int AWBId { get; set; }

        [Required]
        public AWBStatus Status { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class AWBResponseDto
    {
        public int Id { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public string Status { get; set; } = string.Empty;

        // Shipper
        public string ShipperName { get; set; } = string.Empty;
        public string ShipperAddress { get; set; } = string.Empty;
        public string ShipperPhone { get; set; } = string.Empty;

        // Consignee
        public string ConsigneeName { get; set; } = string.Empty;
        public string ConsigneeAddress { get; set; } = string.Empty;
        public string ConsigneePhone { get; set; } = string.Empty;

        // Cargo
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Pieces { get; set; }
        public string? CargoDescription { get; set; }
        public string? FlightNumber { get; set; }

        // Charges
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal SecurityCharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalCharges { get; set; }
        public string Currency { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; }

        public static AWBResponseDto From(AWB a) => new()
        {
            Id = a.Id,
            AWBNumber = a.AWBNumber,
            BookingId = a.BookingId,
            Status = a.Status.ToString(),
            ShipperName = a.ShipperName,
            ShipperAddress = a.ShipperAddress,
            ShipperPhone = a.ShipperPhone,
            ConsigneeName = a.ConsigneeName,
            ConsigneeAddress = a.ConsigneeAddress,
            ConsigneePhone = a.ConsigneePhone,
            Origin = a.Origin,
            Destination = a.Destination,
            Weight = a.Weight,
            Pieces = a.Pieces,
            CargoDescription = a.CargoDescription,
            FlightNumber = a.FlightNumber,
            WeightCharge = a.WeightCharge,
            FuelSurcharge = a.FuelSurcharge,
            SecurityCharge = a.SecurityCharge,
            Tax = a.Tax,
            TotalCharges = a.TotalCharges,
            Currency = a.Currency,
            IssueDate = a.IssueDate
        };
    }
}
