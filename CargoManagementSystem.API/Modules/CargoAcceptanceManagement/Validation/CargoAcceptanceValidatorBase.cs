namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation
{
    // Each concrete validator only implements its own check;
    // this base class handles wiring to the next link.
    public abstract class CargoAcceptanceValidatorBase : ICargoAcceptanceValidator
    {
        private ICargoAcceptanceValidator? _next;

        public ICargoAcceptanceValidator SetNext(ICargoAcceptanceValidator next)
        {
            _next = next;
            return next; // allows fluent chaining: a.SetNext(b).SetNext(c)
        }

        public async Task HandleAsync(CargoAcceptanceContext context)
        {
            await ValidateAsync(context);   // throws if this link rejects

            if (_next != null)
                await _next.HandleAsync(context);
        }

        protected abstract Task ValidateAsync(CargoAcceptanceContext context);
    }
}