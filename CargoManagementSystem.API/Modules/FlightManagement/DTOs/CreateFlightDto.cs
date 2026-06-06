using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.FlightManagement.Models;

namespace CargoManagementSystem.API.Modules.FlightManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateFlightDto
    {
        [Required(ErrorMessage = "Flight number is required")]
        [StringLength(10)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Origin is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. KUL")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. LHR")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departure time is required")]
        public DateTime DepartureTime { get; set; }

        [Required(ErrorMessage = "Arrival time is required")]
        public DateTime ArrivalTime { get; set; }

        [Required(ErrorMessage = "Aircraft is required")]
        public int AircraftId { get; set; }
    }

    public class UpdateFlightStatusDto
    {
        [Required]
        public FlightStatus Status { get; set; }

        public string? Remarks { get; set; }
    }

    public class UpdateFlightDto
    {
        public DateTime? DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string? Remarks { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class FlightResponseDto
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal RemainingCapacity { get; set; }
        public decimal TotalCapacity { get; set; }
        public decimal UtilizationPct { get; set; }
        public string AircraftType { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public int ULDCount { get; set; }
        public string FlightDuration { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public static FlightResponseDto From(Flight f) => new()
        {
            Id = f.Id,
            FlightNumber = f.FlightNumber,
            Origin = f.Origin,
            Destination = f.Destination,
            DepartureTime = f.DepartureTime,
            ArrivalTime = f.ArrivalTime,
            Status = f.Status.ToString(),
            RemainingCapacity = f.RemainingCapacity,
            TotalCapacity = f.Aircraft?.CargoCapacity ?? 0,
            UtilizationPct = f.Aircraft?.CargoCapacity > 0
                ? Math.Round((f.Aircraft.CargoCapacity - f.RemainingCapacity)
                    / f.Aircraft.CargoCapacity * 100, 1)
                : 0,
            AircraftType = f.Aircraft?.AircraftType ?? string.Empty,
            RegistrationNumber = f.Aircraft?.RegistrationNumber ?? string.Empty,
            BookingCount = f.Bookings?.Count ?? 0,
            ULDCount = f.ULDs?.Count ?? 0,
            FlightDuration = FormatDuration(f.DepartureTime, f.ArrivalTime),
            CreatedAt = f.CreatedAt
        };

        private static string FormatDuration(DateTime dep, DateTime arr)
        {
            if (arr <= dep) return "N/A";
            var duration = arr - dep;
            return duration.Minutes > 0
                ? $"{(int)duration.TotalHours}h {duration.Minutes}m"
                : $"{(int)duration.TotalHours}h";
        }
    }

    public class FlightCapacityDto
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal TotalCapacity { get; set; }
        public decimal UsedCapacity { get; set; }
        public decimal RemainingCapacity { get; set; }
        public decimal UtilizationPct { get; set; }
        public int TotalBookings { get; set; }
        public int TotalULDs { get; set; }
    }

    public class FlightSummaryDto
    {
        public int Total { get; set; }
        public int Scheduled { get; set; }
        public int Boarding { get; set; }
        public int InFlight { get; set; }
        public int Arrived { get; set; }
        public int Delayed { get; set; }
        public int Cancelled { get; set; }
        public int TodayFlights { get; set; }
    }
}
