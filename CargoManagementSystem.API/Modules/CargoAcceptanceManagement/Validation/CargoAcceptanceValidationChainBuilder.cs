using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation
{
    public class CargoAcceptanceValidationChainBuilder
    {
        private readonly BasicFieldsValidator _basicFields;
        private readonly BookingExistsValidator _bookingExists;
        private readonly BookingNotCancelledValidator _bookingNotCancelled;
        private readonly DuplicateAcceptanceValidator _duplicateAcceptance;

        public CargoAcceptanceValidationChainBuilder(
            BasicFieldsValidator basicFields,
            BookingExistsValidator bookingExists,
            BookingNotCancelledValidator bookingNotCancelled,
            DuplicateAcceptanceValidator duplicateAcceptance)
        {
            _basicFields = basicFields;
            _bookingExists = bookingExists;
            _bookingNotCancelled = bookingNotCancelled;
            _duplicateAcceptance = duplicateAcceptance;
        }

        public ICargoAcceptanceValidator Build()
        {
            // Order matters: cheap checks first, DB-dependent checks after
            _basicFields.SetNext(_bookingExists)
                        .SetNext(_bookingNotCancelled)
                        .SetNext(_duplicateAcceptance);

            return _basicFields;
        }
    }
}