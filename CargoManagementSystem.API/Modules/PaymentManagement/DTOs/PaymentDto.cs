using CargoManagementSystem.API.Modules.PaymentManagement.Models;

namespace CargoManagementSystem.API.Modules.PaymentManagement.DTOs
{
    public class PaymentDto
    {
        public int InvoiceId { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod Method
        { get; set; }
    }
}