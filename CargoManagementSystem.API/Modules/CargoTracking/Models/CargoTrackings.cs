using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.CargoTracking.Models
{
    public class CargoTrackings
    {
        public int Id { get; set; }

        public string AWBNumber { get; set; } = string.Empty;

        public int BookingId { get; set; }

        public TrackingStatus Status { get; set; } = TrackingStatus.Received;

        public string Location { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
