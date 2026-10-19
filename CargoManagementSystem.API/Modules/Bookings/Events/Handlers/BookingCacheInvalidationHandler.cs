using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Modules.Bookings.Caching;

namespace CargoManagementSystem.API.Modules.Bookings.Events.Handlers
{
    public class BookingCacheInvalidationHandler : IDomainEventHandler<BookingCreatedEvent>
    {
        private readonly IBookingCacheInvalidator _invalidator;

        public BookingCacheInvalidationHandler(IBookingCacheInvalidator invalidator)
        {
            _invalidator = invalidator;
        }

        public Task HandleAsync(BookingCreatedEvent domainEvent)
        {
            _invalidator.InvalidateAll();
            return Task.CompletedTask;
        }
    }
}