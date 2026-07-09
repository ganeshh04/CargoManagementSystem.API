// ═══════════════════════════════════════════════════════════
// RouteManagement/Models/CargoRoute.cs
// ═══════════════════════════════════════════════════════════
// namespace CargoManagementSystem.API.Modules.RouteManagement.Models

namespace CargoManagementSystem.API.Modules.RouteManagement.Models
{
    public class CargoRoute
    {
        public int Id { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Distance { get; set; }          // km
        public int FlightDuration { get; set; }        // minutes
        public decimal BaseRate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
