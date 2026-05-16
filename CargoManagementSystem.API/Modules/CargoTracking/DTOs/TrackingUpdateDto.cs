using CargoManagementSystem.API.Modules.CargoTracking.Models;

namespace CargoManagementSystem.API.Modules.CargoTracking.DTOs
{
    public class TrackingUpdateDto
    {
        public int BookingId { get; set; }

        public TrackingStatus Status { get; set; }

        public string Location { get; set; }

        public string Remarks { get; set; }
    }
}