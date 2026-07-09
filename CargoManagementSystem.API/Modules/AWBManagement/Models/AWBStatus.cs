namespace CargoManagementSystem.API.Modules.AWBManagement.Models
{
    public enum AWBStatus
    {
        Issued,
        InTransit,
        Delivered,
        OnHold,
        Cancelled,

        // Keep for backward compat
        Created = Issued
    }
}
