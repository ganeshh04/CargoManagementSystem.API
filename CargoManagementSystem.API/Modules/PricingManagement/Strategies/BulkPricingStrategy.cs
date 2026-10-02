using CargoManagementSystem.API.Modules.PricingManagement.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies
{
    public class BulkPricingStrategy : IPricingStrategy
    {
        private const decimal MinimumBulkWeight = 500m;

        public PricingCalculationResult Calculate(decimal weight)
        {
            // Below threshold, bulk discount doesn't apply — fall back to standard rate
            decimal ratePerKg = weight >= MinimumBulkWeight ? 10m : 15m;

            decimal weightCharge = weight * ratePerKg;
            decimal fuel = weight * 2.0m;           // slightly reduced fuel surcharge for bulk
            decimal security = weight * 1.0m;
            decimal tax = (weightCharge + fuel + security) * 0.05m;
            decimal total = weightCharge + fuel + security + tax;

            return new PricingCalculationResult
            {
                RatePerKg = ratePerKg,
                WeightCharge = weightCharge,
                FuelSurcharge = fuel,
                SecuritySurcharge = security,
                Tax = tax,
                TotalAmount = total
            };
        }
    }
}