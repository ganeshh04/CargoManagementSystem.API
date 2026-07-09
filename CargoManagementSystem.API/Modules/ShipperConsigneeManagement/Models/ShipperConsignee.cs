using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models
{
    public class ShipperConsignee
    {
        public int Id { get; set; }

        // Shipper or Consignee
        public string Type { get; set; } = "Shipper";

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Tax/VAT Number
        public string? TaxNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
