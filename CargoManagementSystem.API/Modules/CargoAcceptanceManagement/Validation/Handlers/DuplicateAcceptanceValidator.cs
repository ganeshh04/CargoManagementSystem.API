using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Repository;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers
{
    public class DuplicateAcceptanceValidator : CargoAcceptanceValidatorBase
    {
        private readonly ICargoAcceptanceRepository _repo;

        public DuplicateAcceptanceValidator(ICargoAcceptanceRepository repo)
        {
            _repo = repo;
        }

        protected override async Task ValidateAsync(CargoAcceptanceContext context)
        {
            var existing = await _repo.GetByBookingIdAsync(context.Dto.BookingId);

            if (existing != null && existing.Status == AcceptanceStatus.Accepted)
                throw new ConflictException(
                    $"Cargo for Booking {context.Booking!.AWBNumber} is already accepted.");

            context.ExistingAcceptance = existing;
        }
    }
}