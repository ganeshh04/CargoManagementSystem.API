using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CargoManagementSystem.API.Modules.FlightManagement.Models
{
    public class Flight
    {
        public int Id { get; set; }

        // e.g. MH-001, MH-002
       
        public string FlightNumber { get; set; } = string.Empty;

        // IATA codes
       
        public string Origin { get; set; } = string.Empty;

       
        public string Destination { get; set; } = string.Empty;

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

        // Cargo capacity remaining (kg)
        public decimal RemainingCapacity { get; set; }

        // Aircraft assigned
        public int AircraftId { get; set; }

        
        public Aircraft Aircraft { get; set; } = null!;

        // Navigation properties
        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<ULD> ULDs { get; set; } = new List<ULD>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// PostgreSQL xmin-based optimistic concurrency token.
        /// Automatically changes whenever the flight row is updated.
        /// </summary>
        public uint RowVersion { get; set; }
    }
}
