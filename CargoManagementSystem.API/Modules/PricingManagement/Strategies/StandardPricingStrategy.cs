using CargoManagementSystem.API.Modules.PricingManagement.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies
{
    public class StandardPricingStrategy : IPricingStrategy
    {
        public PricingCalculationResult Calculate(decimal weight)
        {
            decimal ratePerKg = 15m;
            decimal weightCharge = weight * ratePerKg;
            decimal fuel = weight * 2.5m;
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