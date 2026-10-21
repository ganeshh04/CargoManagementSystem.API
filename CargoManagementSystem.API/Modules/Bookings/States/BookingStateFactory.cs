using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.States;

public static class BookingStateFactory
{
    public static BookingState For(BookingStatus status) => status switch
    {
        BookingStatus.Pending => new PendingState(),
        BookingStatus.Confirmed => new ConfirmedState(),
        BookingStatus.AssignedToFlight => new AssignedToFlightState(),
        BookingStatus.InTransit => new InTransitState(),
        BookingStatus.Delivered => new DeliveredState(),
        BookingStatus.Cancelled => new CancelledState(),
        BookingStatus.Expired => new ExpiredState(),
        _ => throw new InvalidOperationException($"No state defined for {status}.")
    };
}