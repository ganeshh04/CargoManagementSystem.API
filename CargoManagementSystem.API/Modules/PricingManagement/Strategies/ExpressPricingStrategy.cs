using CargoManagementSystem.API.Modules.PricingManagement.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies
{
    public class ExpressPricingStrategy : IPricingStrategy
    {
        public PricingCalculationResult Calculate(decimal weight)
        {
            decimal ratePerKg = 25m;               // higher base rate
            decimal weightCharge = weight * ratePerKg;
            decimal fuel = weight * 3.5m;           // higher fuel surcharge
            decimal security = weight * 1.5m;
            decimal priorityFee = weightCharge * 0.20m;  // 20% priority handling fee
            decimal tax = (weightCharge + fuel + security + priorityFee) * 0.05m;
            decimal total = weightCharge + fuel + security + priorityFee + tax;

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