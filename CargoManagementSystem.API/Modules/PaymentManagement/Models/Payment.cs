using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        [ForeignKey(nameof(InvoiceId))]
        public Invoice Invoice { get; set; } = null!;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        // e.g. TXN-3F2A9B1C
        [StringLength(50)]
        public string TransactionReference { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Remarks { get; set; }

        // Staff who recorded the payment
        [StringLength(200)]
        public string ProcessedBy { get; set; } = string.Empty;

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }
}
