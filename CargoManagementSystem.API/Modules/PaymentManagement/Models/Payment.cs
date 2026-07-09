using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        [ForeignKey(nameof(InvoiceId))]
        public Invoice Invoice { get; set; } = null!;

        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        public string? TransactionReference { get; set; }

        public string? Remarks { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }
}
