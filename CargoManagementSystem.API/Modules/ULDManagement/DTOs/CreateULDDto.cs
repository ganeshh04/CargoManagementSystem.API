using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.ULDManagement.Models;

namespace CargoManagementSystem.API.Modules.ULDManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateULDDto
    {
        [Required(ErrorMessage = "ULD number is required")]
        [StringLength(20)]
        public string ULDNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "ULD type is required")]
        [StringLength(10)]
        public string ULDType { get; set; } = string.Empty;

        [Range(1, 99999, ErrorMessage = "Max weight must be greater than 0")]
        public decimal MaxWeight { get; set; }

        public int? FlightId { get; set; }

        public int? AircraftLoadingZoneId { get; set; }
    }

    public class AllocateBookingToULDDto
    {
        [Required(ErrorMessage = "ULD ID is required")]
        public int ULDId { get; set; }

        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }
    }

    public class UpdateULDStatusDto
    {
        [Required]
        public ULDStatus Status { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class ULDResponseDto
    {
        public int Id { get; set; }
        public string ULDNumber { get; set; } = string.Empty;
        public string ULDType { get; set; } = string.Empty;
        public decimal MaxWeight { get; set; }
        public decimal CurrentWeight { get; set; }
        public decimal AvailableWeight { get; set; }
        public decimal UtilizationPct { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? FlightId { get; set; }
        public string? FlightNumber { get; set; }
        public string? LoadingZone { get; set; }
        public DateTime CreatedAt { get; set; }

        public static ULDResponseDto From(ULD u) => new()
        {
            Id = u.Id,
            ULDNumber = u.ULDNumber,
            ULDType = u.ULDType,
            MaxWeight = u.MaxWeight,
            CurrentWeight = u.CurrentWeight,
            AvailableWeight = u.MaxWeight - u.CurrentWeight,
            UtilizationPct = u.MaxWeight > 0
                ? Math.Round(u.CurrentWeight / u.MaxWeight * 100, 1)
                : 0,
            Status = u.Status.ToString(),
            FlightId = u.FlightId,
            FlightNumber = u.Flight?.FlightNumber,
            LoadingZone = u.AircraftLoadingZones?.Zone.ToString(),
            CreatedAt = u.CreatedAt
        };
    }

    public class ULDSummaryDto
    {
        public int Total { get; set; }
        public int Available { get; set; }
        public int Loading { get; set; }
        public int Loaded { get; set; }
        public int InTransit { get; set; }
        public int UnderMaintenance { get; set; }
        public decimal TotalCapacity { get; set; }
        public decimal TotalLoaded { get; set; }
        public decimal OverallUtilizationPct { get; set; }
    }
}
