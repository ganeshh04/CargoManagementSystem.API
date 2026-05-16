namespace CargoManagementSystem.API.Modules.CargoTracking.Models
{
    public enum TrackingStatus
    {
        BookingCreated,
        AssignedToULD,
        LoadedToFlight,
        Departed,
        Arrived,
        OutForDelivery,
        Delivered
    }
}