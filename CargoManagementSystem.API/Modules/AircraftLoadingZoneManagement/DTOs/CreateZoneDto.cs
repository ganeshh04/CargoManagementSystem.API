using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateZoneDto
    {
        [Required(ErrorMessage = "Flight ID is required")]
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Zone type is required")]
        public ZoneType Zone { get; set; }

        [StringLength(50)]
        public string? ZoneName { get; set; }

        [Range(1, 99999, ErrorMessage = "Max weight must be greater than 0")]
        public decimal MaxWeight { get; set; }
    }

    public class AssignZoneDto
    {
        [Required(ErrorMessage = "ULD ID is required")]
        public int ULDId { get; set; }

        [Required(ErrorMessage = "Zone ID is required")]
        public int ZoneId { get; set; }
    }

    public class UpdateZoneWeightDto
    {
        [Range(0, 99999, ErrorMessage = "Weight must be 0 or greater")]
        public decimal CurrentWeight { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class LoadingZoneResponseDto
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string ZoneName { get; set; } = string.Empty;
        public decimal MaxWeight { get; set; }
        public decimal CurrentWeight { get; set; }
        public decimal AvailableWeight { get; set; }
        public decimal UtilizationPct { get; set; }
        public bool IsOverloaded { get; set; }
        public DateTime CreatedAt { get; set; }

        public static LoadingZoneResponseDto From(AircraftLoadingZone z) => new()
        {
            Id = z.Id,
            FlightId = z.FlightId,
            FlightNumber = z.Flight?.FlightNumber ?? string.Empty,
            Zone = z.Zone.ToString(),
            ZoneName = z.ZoneName,
            MaxWeight = z.MaxWeight,
            CurrentWeight = z.CurrentWeight,
            AvailableWeight = z.MaxWeight - z.CurrentWeight,
            UtilizationPct = z.MaxWeight > 0
                ? Math.Round(z.CurrentWeight / z.MaxWeight * 100, 1)
                : 0,
            IsOverloaded = z.CurrentWeight > z.MaxWeight,
            CreatedAt = z.CreatedAt
        };
    }

    public class FlightZoneSummaryDto
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public decimal TotalMaxWeight { get; set; }
        public decimal TotalCurrentWeight { get; set; }
        public decimal TotalAvailableWeight { get; set; }
        public decimal OverallUtilizationPct { get; set; }
        public bool IsBalanced { get; set; }
        public string BalanceStatus { get; set; } = string.Empty;
        public List<LoadingZoneResponseDto> Zones { get; set; } = new();
    }
}
