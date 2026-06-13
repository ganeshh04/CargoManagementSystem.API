using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Models
{
    public class FlightPlan
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; } = null!;

        // Route string e.g. KUL-DXB-LHR
        [StringLength(100)]
        public string Route { get; set; } = string.Empty;

        // Alternate airport in case of diversion
        [StringLength(3)]
        public string AlternateAirport { get; set; } = string.Empty;

        // Fuel planning (kg)
        public decimal FuelLoad { get; set; }
        public decimal EstimatedFuelBurn { get; set; }

        // Flight parameters
        public int CruiseAltitude { get; set; }   // feet e.g. 35000
        public int CruiseSpeed { get; set; }       // knots e.g. 480
        public string FlightLevel { get; set; } = string.Empty; // e.g. FL350

        // Cargo summary
        public decimal PlannedWeight { get; set; }
        public int TotalBookings { get; set; }

        // Weight & Balance
        public decimal ForwardZoneWeight { get; set; }
        public decimal MidZoneWeight { get; set; }
        public decimal AftZoneWeight { get; set; }
        public bool IsBalanced { get; set; }

        public bool IsFinalized { get; set; } = false;

        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        public DateTime? FinalizedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
