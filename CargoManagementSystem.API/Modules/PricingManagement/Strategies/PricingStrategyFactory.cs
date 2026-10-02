using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Strategies
{
    public class PricingStrategyFactory : IPricingStrategyFactory
    {
        private readonly Dictionary<ShippingSpeed, IPricingStrategy> _strategies;

        public PricingStrategyFactory(
            StandardPricingStrategy standard,
            ExpressPricingStrategy express,
            BulkPricingStrategy bulk)
        {
            _strategies = new Dictionary<ShippingSpeed, IPricingStrategy>
            {
                { ShippingSpeed.Standard, standard },
                { ShippingSpeed.Express, express },
                { ShippingSpeed.Bulk, bulk }
            };
        }

        public IPricingStrategy GetStrategy(ShippingSpeed speed)
        {
            if (_strategies.TryGetValue(speed, out var strategy))
                return strategy;

            // Fallback — should never happen since enum is closed, but defensive
            return _strategies[ShippingSpeed.Standard];
        }
    }
}