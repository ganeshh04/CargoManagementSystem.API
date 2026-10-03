namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation
{
    public interface ICargoAcceptanceValidator
    {
        ICargoAcceptanceValidator SetNext(ICargoAcceptanceValidator next);
        Task HandleAsync(CargoAcceptanceContext context);
    }
}