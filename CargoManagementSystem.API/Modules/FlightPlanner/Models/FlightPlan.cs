// ═══════════════════════════════════════════════════════════
// FlightPlanner/Models/FlightPlan.cs
// ═══════════════════════════════════════════════════════════
namespace CargoManagementSystem.API.Modules.FlightPlanner.Models
{
    public class FlightPlan
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string Route { get; set; } = string.Empty;          // KHI-DXB-LHR
        public string AlternateAirport { get; set; } = string.Empty;
        public decimal FuelLoad { get; set; }                      // kg
        public decimal EstimatedFuelBurn { get; set; }
        public int CruiseAltitude { get; set; }                    // feet
        public int CruiseSpeed { get; set; }                       // knots
        public string FlightLevel { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
