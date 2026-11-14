using CargoManagementSystem.API.Common.Commands;
using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.States;

namespace CargoManagementSystem.API.Modules.Bookings.Commands
{
    public class CancelBookingCommand : IUndoableCommand
    {
        private readonly int _bookingId;
        private readonly AppDbContext _context;
        private readonly IBookingRepository _repo;

        // State captured by Execute: exactly what Undo needs
        public Booking? TargetBooking { get; private set; }
        public BookingStatus PreviousStatus { get; private set; }
        public int? FlightId { get; private set; }
        public decimal WeightRestored { get; private set; }

        public CancelBookingCommand(int bookingId, AppDbContext context, IBookingRepository repo)
        {
            _bookingId = bookingId;
            _context = context;
            _repo = repo;
        }

        // Rebuilds the captured state from the saved log (undo happens in a later request)
        public void LoadState(BookingCommandLog log)
        {
            PreviousStatus = log.PreviousStatus;
            FlightId = log.FlightId;
            WeightRestored = log.WeightRestored;
        }

        public async Task ExecuteAsync()
        {
            var booking = await _repo.GetByIdAsync(_bookingId)
                ?? throw new NotFoundException("Booking", _bookingId);

            //// Same rules your old Cancel() had
            //if (booking.BookingStatus == BookingStatus.Cancelled)
            //    throw new ConflictException("Booking is already cancelled.");

            //if (booking.BookingStatus == BookingStatus.Delivered)
            //    throw new BusinessException("Cannot cancel a delivered booking.");

            BookingStateFactory.For(booking.BookingStatus).EnsureCanCancel();

            // Capture state BEFORE changing anything. This is what makes Undo possible.
            TargetBooking = booking;
            PreviousStatus = booking.BookingStatus;
            FlightId = booking.FlightId;
            WeightRestored = booking.Weight;

            if (booking.FlightId.HasValue)
            {
                var flight = await _context.Flights.FindAsync(booking.FlightId.Value);
                if (flight != null)
                    flight.RemainingCapacity += booking.Weight;
            }

            booking.BookingStatus = BookingStatus.Cancelled;
            // No save here: the invoker saves everything in one transaction
        }

        public async Task UndoAsync()
        {
            var booking = await _repo.GetByIdAsync(_bookingId)
                ?? throw new NotFoundException("Booking", _bookingId);

            TargetBooking = booking;

            if (booking.BookingStatus != BookingStatus.Cancelled)
                throw new BusinessException(
                    "Booking is no longer cancelled, so there is nothing to undo.");

            if (FlightId.HasValue)
            {
                var flight = await _context.Flights.FindAsync(FlightId.Value);

                if (flight == null)
                    throw new BusinessException(
                        "The original flight no longer exists, so the cancellation cannot be undone.");

                //if (flight.Status == FlightStatus.Cancelled ||
                //    flight.Status == FlightStatus.Departed ||
                //    flight.Status == FlightStatus.Arrived)
                //    throw new BusinessException(
                //        $"Flight {flight.FlightNumber} is {flight.Status}, " +
                //        "so the cancellation cannot be undone.");
                if (!FlightStateFactory.For(flight.Status).AcceptsBookings)
                    throw new BusinessException(
                        $"Flight {flight.FlightNumber} is {flight.Status}, " +
                        "so the cancellation cannot be undone.");

                // The compensating-action problem: the capacity this booking released
                // may have been sold to someone else since the cancellation.
                if (flight.RemainingCapacity < WeightRestored)
                    throw new BusinessException(
                        $"Flight {flight.FlightNumber} no longer has {WeightRestored}kg free. " +
                        "The released capacity has been used, so undo is not possible.");

                flight.RemainingCapacity -= WeightRestored;
            }

            booking.BookingStatus = PreviousStatus;
        }
    }
}