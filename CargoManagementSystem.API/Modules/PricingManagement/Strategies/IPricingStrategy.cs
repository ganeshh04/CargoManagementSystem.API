using CargoManagementSystem.API.Modules.PricingManagement.Models;
namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies

{
    public interface IPricingStrategy
    {
        PricingCalculationResult Calculate(decimal weight);
    }
}
