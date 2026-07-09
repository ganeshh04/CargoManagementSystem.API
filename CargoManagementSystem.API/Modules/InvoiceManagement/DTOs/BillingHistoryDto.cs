using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.DTOs
{
    public class UpdateInvoiceStatusDto
    {
        [Required] public PaymentStatus Status { get; set; }
        [StringLength(500)] public string? Notes { get; set; }
    }

    public class InvoiceResponseDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public decimal SubTotal { get; set; }
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal SecurityCharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime IssuedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public bool IsOverdue { get; set; }
        public string? Notes { get; set; }

        public static InvoiceResponseDto From(Invoice i) => new()
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            BookingId = i.BookingId,
            AWBNumber = i.Booking?.AWBNumber ?? string.Empty,
            CustomerName = i.Booking?.CustomerName ?? string.Empty,
            Origin = i.Booking?.Origin ?? string.Empty,
            Destination = i.Booking?.Destination ?? string.Empty,
            Weight = i.Booking?.Weight ?? 0,
            SubTotal = i.SubTotal,
            WeightCharge = i.WeightCharge,
            FuelSurcharge = i.FuelSurcharge,
            SecurityCharge = i.SecurityCharge,
            Tax = i.Tax,
            TotalAmount = i.TotalAmount,
            Currency = i.Currency,
            Status = i.Status.ToString(),
            IssuedDate = i.IssuedDate,
            DueDate = i.DueDate,
            PaidDate = i.PaidDate,
            IsOverdue = i.Status == PaymentStatus.Pending && i.DueDate < DateTime.UtcNow,
            Notes = i.Notes
        };
    }

    public class BillingHistoryDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public string AWBNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
    }

    public class InvoiceSummaryDto
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Paid { get; set; }
        public int Overdue { get; set; }
        public int Cancelled { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PaidRevenue { get; set; }
        public decimal PendingRevenue { get; set; }
    }
}
