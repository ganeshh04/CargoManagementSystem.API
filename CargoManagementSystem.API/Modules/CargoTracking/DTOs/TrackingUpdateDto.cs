using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.CargoTracking.Models;

namespace CargoManagementSystem.API.Modules.CargoTracking.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class TrackingUpdateDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public TrackingStatus Status { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [StringLength(3)]
        public string? LocationCode { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(200)]
        public string? UpdatedBy { get; set; }

        // Optional override — defaults to UtcNow
        public DateTime? EventTime { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class TrackingEventDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string LocationCode { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime EventTime { get; set; }

        public static TrackingEventDto From(CargoTrackings t) => new()
        {
            Id = t.Id,
            Status = t.Status.ToString(),
            Location = t.Location,
            LocationCode = t.LocationCode,
            Remarks = t.Remarks,
            UpdatedBy = t.UpdatedBy,
            EventTime = t.EventTime
        };
    }

    public class TrackingTimelineDto
    {
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string CurrentStatus { get; set; } = string.Empty;
        public string CurrentLocation { get; set; } = string.Empty;
        public DateTime? LastUpdate { get; set; }
        public bool IsDelivered { get; set; }
        public List<TrackingEventDto> Timeline { get; set; } = new();
    }
}
