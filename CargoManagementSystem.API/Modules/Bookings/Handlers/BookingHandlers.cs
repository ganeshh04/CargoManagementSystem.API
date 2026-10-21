using CargoManagementSystem.API.Common.Mediator;
using CargoManagementSystem.API.Modules.Bookings.Commands;

namespace CargoManagementSystem.API.Modules.Bookings.Handlers
{
    public record CancelBookingRequest(int BookingId, int UserId) : IRequest<string>;
    public record UndoCancelBookingRequest(int BookingId, int UserId) : IRequest<string>;

    public class CancelBookingHandler : IRequestHandler<CancelBookingRequest, string>
    {
        private readonly BookingCommandService _service;
        public CancelBookingHandler(BookingCommandService service) => _service = service;

        public Task<string> HandleAsync(CancelBookingRequest r)
            => _service.CancelAsync(r.BookingId, r.UserId);
    }

    public class UndoCancelBookingHandler : IRequestHandler<UndoCancelBookingRequest, string>
    {
        private readonly BookingCommandService _service;
        public UndoCancelBookingHandler(BookingCommandService service) => _service = service;

        public Task<string> HandleAsync(UndoCancelBookingRequest r)
            => _service.UndoCancelAsync(r.BookingId, r.UserId);
    }
}