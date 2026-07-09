using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models
{
    public class AircraftLoadingZone
    {
        public int Id { get; set; }

        public string ZoneName { get; set; } = string.Empty;

        public ZoneType Zone { get; set; }

        public decimal MaxWeight { get; set; }

        public decimal CurrentWeight { get; set; }

        public int AircraftId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
