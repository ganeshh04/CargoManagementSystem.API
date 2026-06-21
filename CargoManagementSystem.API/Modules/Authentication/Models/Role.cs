namespace CargoManagementSystem.API.Modules.Authentication.Models
{
    // Standardized to match [Authorize(Roles = "Admin,Manager,Staff")]
    // used across every existing module (Booking, Flight, ULD, Warehouse,
    // Invoice, Payment, Revenue, DangerousGoods, Dashboard, etc.)
    //
    // Mapping from the original 5-role design:
    //   Admin           → Admin
    //   CargoManager    → Manager
    //   FlightPlanner   → Manager
    //   BookingAgent    → Staff
    //   WarehouseStaff  → Staff
    public enum Role
    {
        Admin,
        Manager,
        Staff
    }
}
