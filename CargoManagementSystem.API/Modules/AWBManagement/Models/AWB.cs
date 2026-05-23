using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.AWBManagement.Models
{
    public class AWB
    {
        public int Id { get; set; }

        public string AWBNumber { get; set; }
            = string.Empty;

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        // Shipper details
        public string ShipperName { get; set; }
            = string.Empty;

        public string ShipperAddress { get; set; }
            = string.Empty;

        public string ShipperPhone { get; set; }
            = string.Empty;

        // Consignee details
        public string ConsigneeName { get; set; }
            = string.Empty;

        public string ConsigneeAddress { get; set; }
            = string.Empty;

        public string ConsigneePhone { get; set; }
            = string.Empty;

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        public AWBStatus Status { get; set; }
    = AWBStatus.Created;
      

        public DateTime LastUpdatedTime
        { get; set; }
            = DateTime.UtcNow;
    }
}