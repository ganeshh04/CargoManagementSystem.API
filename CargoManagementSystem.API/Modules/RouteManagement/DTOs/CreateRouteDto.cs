using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.RouteManagement.Models;

namespace CargoManagementSystem.API.Modules.RouteManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateRouteDto
    {
        [Required(ErrorMessage = "Origin airport code is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. KUL")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination airport code is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. LHR")]
        public string Destination { get; set; } = string.Empty;

        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. DXB")]
        public string? TransitRoute1 { get; set; }

        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. CDG")]
        public string? TransitRoute2 { get; set; }

        [Range(1, 99999, ErrorMessage = "Distance must be greater than 0")]
        public decimal DistanceKm { get; set; }

        [Range(1, 99999, ErrorMessage = "Duration must be greater than 0 minutes")]
        public int EstimatedDurationMinutes { get; set; }

        [Range(0, 99999)]
        public decimal BaseRatePerKg { get; set; }
    }

    public class UpdateRouteDto
    {
        [StringLength(3, MinimumLength = 3)]
        public string? TransitRoute1 { get; set; }

        [StringLength(3, MinimumLength = 3)]
        public string? TransitRoute2 { get; set; }

        [Range(1, 99999)]
        public decimal? DistanceKm { get; set; }

        [Range(1, 99999)]
        public int? EstimatedDurationMinutes { get; set; }

        [Range(0, 99999)]
        public decimal? BaseRatePerKg { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class RouteResponseDto
    {
        public int Id { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string TransitRoute1 { get; set; } = string.Empty;
        public string TransitRoute2 { get; set; } = string.Empty;
        public string FlightPath { get; set; } = string.Empty;
        public decimal DistanceKm { get; set; }
        public int EstimatedDurationMinutes { get; set; }
        public string EstimatedDuration { get; set; } = string.Empty;
        public decimal BaseRatePerKg { get; set; }
        public int Stops { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public static RouteResponseDto From(CargoRoute r) => new()
        {
            Id = r.Id,
            Origin = r.Origin,
            Destination = r.Destination,
            TransitRoute1 = r.TransitRoute1,
            TransitRoute2 = r.TransitRoute2,
            FlightPath = r.FlightPath,
            DistanceKm = r.DistanceKm,
            EstimatedDurationMinutes = r.EstimatedDurationMinutes,
            EstimatedDuration = FormatDuration(r.EstimatedDurationMinutes),
            BaseRatePerKg = r.BaseRatePerKg,
            Stops = r.Stops,
            IsActive = r.IsActive,
            CreatedAt = r.CreatedAt
        };

        private static string FormatDuration(int minutes)
        {
            if (minutes <= 0) return "N/A";
            var hours = minutes / 60;
            var mins = minutes % 60;
            return mins > 0 ? $"{hours}h {mins}m" : $"{hours}h";
        }
    }

    public class RouteSummaryDto
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int DirectRoutes { get; set; }
        public int OneStopRoutes { get; set; }
        public int TwoStopRoutes { get; set; }
        public int TotalCountries { get; set; }
    }
}
