namespace CargoManagementSystem.API.Modules.PricingManagement.Models
{
    public class PricingCalculationResult
    {
        public decimal RatePerKg { get; set; }
        public decimal WeightCharge { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal SecuritySurcharge { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
    }
}