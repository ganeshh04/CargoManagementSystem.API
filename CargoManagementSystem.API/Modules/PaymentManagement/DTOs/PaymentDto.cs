using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;

namespace CargoManagementSystem.API.Modules.PaymentManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class PaymentDto
    {
        [Required(ErrorMessage = "Invoice ID is required")]
        public int InvoiceId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        public PaymentMethod Method { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(200)]
        public string? ProcessedBy { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class PaymentResponseDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public decimal InvoiceTotal { get; set; }
        public decimal InvoiceOutstanding { get; set; }
        public string InvoiceStatus { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }

        public static PaymentResponseDto From(Payment p, decimal totalPaidSoFar) => new()
        {
            Id = p.Id,
            InvoiceId = p.InvoiceId,
            InvoiceNumber = p.Invoice?.InvoiceNumber ?? string.Empty,
            AWBNumber = p.Invoice?.Booking?.AWBNumber ?? string.Empty,
            CustomerName = p.Invoice?.Booking?.CustomerName ?? string.Empty,
            Amount = p.Amount,
            Method = p.Method.ToString(),
            TransactionReference = p.TransactionReference,
            Remarks = p.Remarks,
            ProcessedBy = p.ProcessedBy,
            InvoiceTotal = p.Invoice?.TotalAmount ?? 0,
            InvoiceOutstanding = Math.Max((p.Invoice?.TotalAmount ?? 0) - totalPaidSoFar, 0),
            InvoiceStatus = p.Invoice?.Status.ToString() ?? string.Empty,
            PaidAt = p.PaidAt
        };
    }

    public class PaymentSummaryDto
    {
        public int TotalPayments { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal CashTotal { get; set; }
        public decimal BankTransferTotal { get; set; }
        public decimal CreditCardTotal { get; set; }
        public decimal ChequeTotal { get; set; }
        public decimal OnlinePaymentTotal { get; set; }
        public decimal CreditAccountTotal { get; set; }
    }
}
