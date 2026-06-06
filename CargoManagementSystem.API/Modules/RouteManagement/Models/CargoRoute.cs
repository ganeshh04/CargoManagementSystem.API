using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.RouteManagement.Models
{
    public class CargoRoute
    {
        public int Id { get; set; }

        // IATA codes e.g. KUL, DXB, LHR
        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string Destination { get; set; } = string.Empty;

        // Optional transit stops
        [StringLength(3)]
        public string TransitRoute1 { get; set; } = string.Empty;

        [StringLength(3)]
        public string TransitRoute2 { get; set; } = string.Empty;

        // Auto-generated e.g. KUL → DXB → LHR
        public string FlightPath { get; set; } = string.Empty;

        // Total distance in km
        [Range(1, 99999)]
        public decimal DistanceKm { get; set; }

        // Estimated flight duration in minutes
        public int EstimatedDurationMinutes { get; set; }

        // Base freight rate per kg for this route
        public decimal BaseRatePerKg { get; set; }

        // Number of stops (0 = direct, 1 = one stop, 2 = two stops)
        public int Stops { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
