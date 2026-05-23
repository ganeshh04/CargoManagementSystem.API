using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models
{
    public class CargoAcceptance
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        // Security checks
        public bool SecurityChecked { get; set; }

        // X-Ray / screening
        public bool CargoScreened { get; set; }

        // Dangerous goods validation
        public bool DangerousGoodsValidated
        { get; set; }

        // Packaging checklist
        public bool PackagingVerified
        { get; set; }

        public bool DocumentationVerified
        { get; set; }

        public string Remarks { get; set; }
            = string.Empty;

        public AcceptanceStatus Status
        { get; set; }
            = AcceptanceStatus.Pending;

        public DateTime AcceptedDate
        { get; set; }
            = DateTime.UtcNow;
    }
}