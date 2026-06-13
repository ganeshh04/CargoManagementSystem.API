using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.CargoAllocation.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class AllocateCargoDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Flight ID is required")]
        public int FlightId { get; set; }

        [Required(ErrorMessage = "ULD ID is required")]
        public int ULDId { get; set; }
    }

    public class DeallocateCargoDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class AllocationResponseDto
    {
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string Status { get; set; } = string.Empty;
        public string FlightNumber { get; set; } = string.Empty;
        public string ULDNumber { get; set; } = string.Empty;
        public decimal ULDRemainingCapacity { get; set; }
        public decimal FlightRemainingCapacity { get; set; }
    }

    public class AllocationSummaryDto
    {
        public int TotalAllocated { get; set; }
        public int TotalUnallocated { get; set; }
        public decimal TotalAllocatedWeight { get; set; }
    }
}
