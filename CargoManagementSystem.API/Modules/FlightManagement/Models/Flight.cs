using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.FlightManagement.Models
{
    public class Flight
    {
        public int Id { get; set; }

        // e.g. MH-001, MH-002
        [Required]
        [StringLength(10)]
        public string FlightNumber { get; set; } = string.Empty;

        // IATA codes
        [Required]
        [StringLength(3)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string Destination { get; set; } = string.Empty;

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

        // Cargo capacity remaining (kg)
        public decimal RemainingCapacity { get; set; }

        // Aircraft assigned
        public int AircraftId { get; set; }

        [ForeignKey(nameof(AircraftId))]
        public Aircraft Aircraft { get; set; } = null!;

        // Navigation properties
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<ULD> ULDs { get; set; } = new List<ULD>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
