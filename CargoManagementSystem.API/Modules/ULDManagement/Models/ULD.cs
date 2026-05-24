using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ULDManagement.Models
{
    public class ULD
    {
        public int Id { get; set; }

        [Required]
        public string ULDNumber { get; set; }
            = string.Empty;

        [Required]
        public string ULDType { get; set; }
            = string.Empty;

        // Max capacity in KG
        public decimal MaxWeight { get; set; }

        // Current cargo loaded
        public decimal CurrentWeight { get; set; }

        public ULDStatus Status { get; set; }
            = ULDStatus.Available;

        public int? FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight? Flight { get; set; }

        public int? AircraftLoadingZoneId { get; set; }

        [ForeignKey(nameof(AircraftLoadingZoneId))]
        public AircraftLoadingZone AircraftLoadingZones { get; set; }
    }
}