using CargoManagementSystem.API.Common.Mediator;
using CargoManagementSystem.API.Modules.Bookings.Commands;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Services;

namespace CargoManagementSystem.API.Modules.Bookings.Handlers
{
    public record CancelBookingRequest(int BookingId, int UserId) : IRequest<string>;
    public record UndoCancelBookingRequest(int BookingId, int UserId) : IRequest<string>;
    public record GetBookingByIdRequest(int BookingId) : IRequest<Booking>;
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
    public class GetBookingByIdHandler : IRequestHandler<GetBookingByIdRequest, Booking>
    {
        private readonly BookingService _service;
        public GetBookingByIdHandler(BookingService service) => _service = service;

        public Task<Booking> HandleAsync(GetBookingByIdRequest r)
            => _service.GetById(r.BookingId);
    }
}