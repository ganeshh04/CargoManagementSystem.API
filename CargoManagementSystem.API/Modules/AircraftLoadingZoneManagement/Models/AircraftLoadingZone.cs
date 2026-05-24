using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models
{
    public class AircraftLoadingZone
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; }

        public ZoneType Zone
        { get; set; }

        public decimal MaxWeight
        { get; set; }

        public decimal CurrentWeight
        { get; set; }
    }
}