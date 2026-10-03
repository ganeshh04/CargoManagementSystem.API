using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers
{
    public class BookingExistsValidator : CargoAcceptanceValidatorBase
    {
        private readonly AppDbContext _context;

        public BookingExistsValidator(AppDbContext context)
        {
            _context = context;
        }

        protected override async Task ValidateAsync(CargoAcceptanceContext context)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == context.Dto.BookingId)
                ?? throw new NotFoundException("Booking", context.Dto.BookingId);

            context.Booking = booking;   // pass it forward so later handlers/service don't re-fetch
        }
    }
}