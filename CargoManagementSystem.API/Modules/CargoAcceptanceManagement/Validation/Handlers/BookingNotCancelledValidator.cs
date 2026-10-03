using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers
{
    public class BookingNotCancelledValidator : CargoAcceptanceValidatorBase
    {
        protected override Task ValidateAsync(CargoAcceptanceContext context)
        {
            if (context.Booking!.BookingStatus == BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot accept cargo for a cancelled booking.");

            return Task.CompletedTask;
        }
    }
}