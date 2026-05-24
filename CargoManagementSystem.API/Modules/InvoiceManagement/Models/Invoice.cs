using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; }

        public string InvoiceNumber
        { get; set; }
            = string.Empty;

        public decimal Amount { get; set; }

        public PaymentStatus Status
        { get; set; }
            = PaymentStatus.Pending;

        public DateTime InvoiceDate
        { get; set; }
            = DateTime.UtcNow;

        public DateTime DueDate
        { get; set; }

        public string PdfPath { get; set; }
            = string.Empty;
    }
}