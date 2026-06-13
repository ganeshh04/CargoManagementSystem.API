namespace CargoManagementSystem.API.Modules.CargoTracking.Models
{
    public enum TrackingStatus
    {
        Received,
        Accepted,
        InWarehouse,
        LoadedToULD,
        InTransit,
        ArrivedAtDestination,
        OutForDelivery,
        Delivered,
        OnHold,
        Exception
    }
}
