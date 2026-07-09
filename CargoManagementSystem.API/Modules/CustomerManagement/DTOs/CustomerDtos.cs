using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;

namespace CargoManagementSystem.API.Modules.CustomerManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateCustomerDtos
    {
        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Range(0, 9999999, ErrorMessage = "Credit limit must be positive")]
        public decimal CreditLimit { get; set; } = 0;

        public string BillingAccountNo { get; set; } = string.Empty;

        // Regular / Corporate / Agent
        public string CustomerType { get; set; } = "Regular";
    }

    public class UpdateCustomerDto
    {
        [StringLength(200)]
        public string? CustomerName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        [Range(0, 9999999)]
        public decimal? CreditLimit { get; set; }

        public string? BillingAccountNo { get; set; }

        public string? CustomerType { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class CustomerResponseDto
    {
        public int Id { get; set; }
        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal CreditLimit { get; set; }
        public decimal CurrentOutstanding { get; set; }
        public decimal AvailableCredit { get; set; }
        public string BillingAccountNo { get; set; } = string.Empty;
        public string CustomerType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalBookings { get; set; }

        public static CustomerResponseDto From(Customer c) => new()
        {
            Id = c.Id,
            CustomerCode = c.CustomerCode,
            CustomerName = c.CustomerName,
            Email = c.Email,
            Phone = c.Phone,
            Address = c.Address,
            CreditLimit = c.CreditLimit,
            CurrentOutstanding = c.CurrentOutstanding,
            AvailableCredit = c.CreditLimit - c.CurrentOutstanding,
            BillingAccountNo = c.BillingAccountNo,
            CustomerType = c.CustomerType,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            TotalBookings = c.Bookings?.Count ?? 0
        };
    }

    public class CustomerShipmentDto
    {
        public string AWBNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Pieces { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string? FlightNumber { get; set; }
        public decimal? TotalAmount { get; set; }
    }

    public class CustomerSummaryDto
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int CorporateCustomers { get; set; }
        public int AgentCustomers { get; set; }
        public decimal TotalCreditLimit { get; set; }
        public decimal TotalOutstanding { get; set; }
    }
}
