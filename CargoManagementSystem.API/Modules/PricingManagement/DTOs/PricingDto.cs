namespace CargoManagementSystem.API.Modules.PricingManagement.DTOs
{
    public class PricingDto
    {
        public int BookingId { get; set; }

        public decimal RatePerKg { get; set; }

        // percent
        public decimal FuelPercentage
        { get; set; }

        // percent
        public decimal TaxPercentage
        { get; set; }
    }
}