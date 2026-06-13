namespace CargoManagementSystem.API.Modules.Warehouse.Models
{
    public enum WarehouseStatus
    {
        CheckedIn,
        Scanned,
        Stored,
        ReadyForLoading,
        LoadedToFlight,
        Released,
        CheckedOut,
        Damaged,
        Missing
    }
}
