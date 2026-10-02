using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies
{
    public interface IPricingStrategyFactory
    {
        IPricingStrategy GetStrategy(ShippingSpeed speed);
    }
}