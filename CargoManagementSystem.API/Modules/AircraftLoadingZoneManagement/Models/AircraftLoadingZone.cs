using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models
{
    public class AircraftLoadingZone
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; } = null!;

        public ZoneType Zone { get; set; }

        // Zone name e.g. "Forward Zone", "Mid Zone", "Aft Zone"
        [StringLength(50)]
        public string ZoneName { get; set; } = string.Empty;

        // Max weight allowed in this zone (kg)
        [Range(1, 99999)]
        public decimal MaxWeight { get; set; }

        // Current weight loaded in this zone (kg)
        public decimal CurrentWeight { get; set; } = 0;

        // Available space
        public decimal AvailableWeight => MaxWeight - CurrentWeight;

        // Utilization percentage
        public decimal UtilizationPct => MaxWeight > 0
            ? Math.Round(CurrentWeight / MaxWeight * 100, 1)
            : 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
