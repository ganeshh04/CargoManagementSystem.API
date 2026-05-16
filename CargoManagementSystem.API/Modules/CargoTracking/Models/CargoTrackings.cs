using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.CargoTracking.Models
{
    public class CargoTrackings
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        public TrackingStatus Status { get; set; }

        public string Location { get; set; }
            = string.Empty;

        public string Remarks { get; set; }
            = string.Empty;

        public DateTime EventTime { get; set; }
            = DateTime.UtcNow;
    }
}