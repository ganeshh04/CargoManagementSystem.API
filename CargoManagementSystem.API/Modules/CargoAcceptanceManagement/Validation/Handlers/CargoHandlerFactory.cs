using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers
{
    public class CargoHandlerFactory
    {
        private readonly Dictionary<CargoRegistrationType, ICargoRegistrationHandler> _handlers;

        public CargoHandlerFactory(
            GeneralCargoRegistrationHandler general,
            DangerousGoodsRegistrationHandler dangerousGoods,
            SpecialCargoRegistrationHandler specialCargo)
        {
            _handlers = new Dictionary<CargoRegistrationType, ICargoRegistrationHandler>
            {
                { CargoRegistrationType.General, general },
                { CargoRegistrationType.DangerousGoods, dangerousGoods },
                { CargoRegistrationType.SpecialCargo, specialCargo }
            };
        }

        public ICargoRegistrationHandler GetHandler(CargoRegistrationType type)
        {
            if (_handlers.TryGetValue(type, out var handler))
                return handler;

            throw new ArgumentException($"No handler registered for cargo type: {type}");
        }
    }
}