using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ULDManagement.Models
{
    public class ULD
    {
        public int Id { get; set; }

        // e.g. PMC-1234-MH, AKE-5678-MH
        [Required]
        [StringLength(20)]
        public string ULDNumber { get; set; } = string.Empty;

        // PMC / AKE / LD3 / PAG / PGA
        [Required]
        [StringLength(10)]
        public string ULDType { get; set; } = string.Empty;

        // Max capacity (kg)
        [Range(1, 99999)]
        public decimal MaxWeight { get; set; }

        // Current cargo loaded (kg)
        public decimal CurrentWeight { get; set; } = 0;

        // Available space
        public decimal AvailableWeight => MaxWeight - CurrentWeight;

        public ULDStatus Status { get; set; } = ULDStatus.Available;

        // Assigned flight
        public int? FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight? Flight { get; set; }

        // Assigned loading zone
        public int? AircraftLoadingZoneId { get; set; }

        [ForeignKey(nameof(AircraftLoadingZoneId))]
        public AircraftLoadingZone? AircraftLoadingZones { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
