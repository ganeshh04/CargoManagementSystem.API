using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.FlightPlanner.Models;

namespace CargoManagementSystem.API.Modules.FlightPlanner.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateFlightPlanDto
    {
        [Required(ErrorMessage = "Flight ID is required")]
        public int FlightId { get; set; }

        [StringLength(3)]
        public string? AlternateAirport { get; set; }

        [Range(1, 9999999)]
        public decimal? FuelLoad { get; set; }

        [Range(1, 999999)]
        public decimal? EstimatedFuelBurn { get; set; }

        [Range(1000, 60000)]
        public int? CruiseAltitude { get; set; }

        [Range(100, 1000)]
        public int? CruiseSpeed { get; set; }

        [StringLength(10)]
        public string? FlightLevel { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }

    public class FinalizePlanDto
    {
        [StringLength(500)]
        public string? Remarks { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class FlightPlanResponseDto
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string AlternateAirport { get; set; } = string.Empty;
        public decimal FuelLoad { get; set; }
        public decimal EstimatedFuelBurn { get; set; }
        public int CruiseAltitude { get; set; }
        public int CruiseSpeed { get; set; }
        public string FlightLevel { get; set; } = string.Empty;
        public decimal PlannedWeight { get; set; }
        public decimal TotalCapacity { get; set; }
        public decimal UtilizationPct { get; set; }
        public int TotalBookings { get; set; }
        public decimal ForwardZoneWeight { get; set; }
        public decimal MidZoneWeight { get; set; }
        public decimal AftZoneWeight { get; set; }
        public bool IsBalanced { get; set; }
        public bool IsFinalized { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime? FinalizedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public static FlightPlanResponseDto From(FlightPlan p) => new()
        {
            Id = p.Id,
            FlightId = p.FlightId,
            FlightNumber = p.Flight?.FlightNumber ?? string.Empty,
            Origin = p.Flight?.Origin ?? string.Empty,
            Destination = p.Flight?.Destination ?? string.Empty,
            Route = p.Route,
            AlternateAirport = p.AlternateAirport,
            FuelLoad = p.FuelLoad,
            EstimatedFuelBurn = p.EstimatedFuelBurn,
            CruiseAltitude = p.CruiseAltitude,
            CruiseSpeed = p.CruiseSpeed,
            FlightLevel = p.FlightLevel,
            PlannedWeight = p.PlannedWeight,
            TotalCapacity = p.Flight?.Aircraft?.CargoCapacity ?? 0,
            UtilizationPct = p.Flight?.Aircraft?.CargoCapacity > 0
                ? Math.Round(p.PlannedWeight / p.Flight.Aircraft.CargoCapacity * 100, 1)
                : 0,
            TotalBookings = p.TotalBookings,
            ForwardZoneWeight = p.ForwardZoneWeight,
            MidZoneWeight = p.MidZoneWeight,
            AftZoneWeight = p.AftZoneWeight,
            IsBalanced = p.IsBalanced,
            IsFinalized = p.IsFinalized,
            Remarks = p.Remarks,
            FinalizedAt = p.FinalizedAt,
            CreatedAt = p.CreatedAt
        };
    }
}
