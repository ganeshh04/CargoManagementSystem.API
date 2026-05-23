using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Models
{
    public class DangerousGood
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        public DGClassification
            Classification
        { get; set; }

        // Example: UN3480
        public string UNNumber { get; set; }
            = string.Empty;

        // ICAO packaging rules
        public string PackagingInstruction
        { get; set; }
            = string.Empty;

        public string Restrictions
        { get; set; }
            = string.Empty;

        public bool Approved { get; set; }

        public DateTime CreatedDate
        { get; set; }
            = DateTime.UtcNow;
    }
}