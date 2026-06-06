using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string CustomerCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // Credit account
        public decimal CreditLimit { get; set; } = 0;

        public decimal CurrentOutstanding { get; set; } = 0;

        public string BillingAccountNo { get; set; } = string.Empty;

        // Customer type: Regular / Corporate / Agent
        public string CustomerType { get; set; } = "Regular";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
