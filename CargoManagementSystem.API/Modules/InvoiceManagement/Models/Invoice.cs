using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking Booking { get; set; } = null!;

        public decimal SubTotal { get; set; }
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal SecurityCharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Amount { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public DateTime IssuedDate { get; set; } = DateTime.UtcNow;
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(30);
        public DateTime? PaidDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
