using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ULDManagement.Models
{
    public class ULD
    {
        public int Id { get; set; }

        [Required]
        public string ULDNumber { get; set; } = string.Empty;

        // PMC / AKE / LD3 / PAG
        [Required]
        public string ULDType { get; set; } = string.Empty;

        public decimal MaxWeight { get; set; }
        public decimal CurrentWeight { get; set; }

        public ULDStatus Status { get; set; } = ULDStatus.Available;

        public int? FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight? Flight { get; set; }

        public int? AircraftLoadingZoneId { get; set; }

        [ForeignKey(nameof(AircraftLoadingZoneId))]
        public AircraftLoadingZone? AircraftLoadingZones { get; set; }
    }
}
