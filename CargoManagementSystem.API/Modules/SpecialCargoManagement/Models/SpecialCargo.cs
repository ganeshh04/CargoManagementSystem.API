using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.SpecialCargoManagement.Models
{
    public class SpecialCargo
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        public SpecialCargoType CargoType
        { get; set; }

        // Example:
        // Temperature Controlled
        // Handle With Care
        // Keep Upright

        public string HandlingInstructions
        { get; set; }
            = string.Empty;

        // Example:
        // 2°C–8°C for Pharma

        public string StorageRequirement
        { get; set; }
            = string.Empty;

        public bool Approved { get; set; }

        public DateTime CreatedDate
        { get; set; }
            = DateTime.UtcNow;
    }
}