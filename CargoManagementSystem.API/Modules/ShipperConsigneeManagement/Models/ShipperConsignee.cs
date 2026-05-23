using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models
{
    public class ShipperConsignee
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        // Shipper
        public string ShipperName { get; set; }
            = string.Empty;

        public string ShipperAddress { get; set; }
            = string.Empty;

        public string ShipperPhone { get; set; }
            = string.Empty;

        public string ShipperEmail { get; set; }
            = string.Empty;

        // Consignee
        public string ConsigneeName { get; set; }
            = string.Empty;

        public string ConsigneeAddress { get; set; }
            = string.Empty;

        public string ConsigneePhone { get; set; }
            = string.Empty;

        public string ConsigneeEmail { get; set; }
            = string.Empty;
    }
}