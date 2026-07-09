using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.SpecialCargoManagement.Models
{
    public class SpecialCargo
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        public SpecialCargoType CargoType { get; set; }

        // e.g. temperature range for pharmaceuticals
        public string? SpecialInstructions { get; set; }

        public bool RequiresRefrigeration { get; set; } = false;

        public decimal? TemperatureMin { get; set; }
        public decimal? TemperatureMax { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
