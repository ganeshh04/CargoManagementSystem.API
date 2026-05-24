using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs
{
    public class CreateZoneDto
    {
        public int FlightId { get; set; }

        public ZoneType Zone
        { get; set; }

        public decimal MaxWeight
        { get; set; }
    }
}
