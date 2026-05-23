using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.FlightManagement.Models
{
    public class Flight
    {
        public int Id { get; set; }

        [Required]
        public string FlightNumber { get; set; }
            = string.Empty;

        public string Origin { get; set; }
            = string.Empty;

        public string Destination { get; set; }
            = string.Empty;

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public FlightStatus Status { get; set; }
            = FlightStatus.Scheduled;

        public int AircraftId { get; set; }

        [ForeignKey(nameof(AircraftId))]
        public Aircraft Aircraft { get; set; }

        // Assigned cargo
        public ICollection<Booking> Bookings
        { get; set; } = new List<Booking>();
        public decimal RemainingCapacity { get; set; }
    }
}