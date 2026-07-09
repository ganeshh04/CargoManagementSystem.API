namespace CargoManagementSystem.API.Modules.Warehouse.Models
{
    public enum WarehouseStatus
    {
        CheckedIn,
        Stored,
        ReadyForLoading,
        LoadedToFlight,
        CheckedOut,
        Damaged,
        Missing
    }
}
