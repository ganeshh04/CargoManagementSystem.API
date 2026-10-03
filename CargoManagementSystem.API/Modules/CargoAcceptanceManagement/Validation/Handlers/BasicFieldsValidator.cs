using CargoManagementSystem.API.Common.Exceptions;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers
{
    public class BasicFieldsValidator : CargoAcceptanceValidatorBase
    {
        protected override Task ValidateAsync(CargoAcceptanceContext context)
        {
            var errors = new List<string>();

            if (context.Dto.ActualWeight <= 0)
                errors.Add("Actual weight must be greater than 0.");

            if (context.Dto.ActualPieces <= 0)
                errors.Add("Actual pieces must be at least 1.");

            if (errors.Any())
                throw new ValidationException(errors);

            return Task.CompletedTask;
        }
    }
}