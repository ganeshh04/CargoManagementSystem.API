namespace CargoManagementSystem.API.Modules.Bookings.Models
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        AssignedToFlight,
        InTransit,
        Delivered,
        Cancelled,
        Expired,
    }
}
