using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Repository
{
    public interface IShipperConsigneeRepository
    {
        Task<ShipperConsignee?> GetByIdAsync(int id);
        Task<ShipperConsignee?> GetByBookingIdAsync(int bookingId);
        Task<List<ShipperConsignee>> GetAllAsync();
        Task AddAsync(ShipperConsignee shipperConsignee);
        Task SaveChangesAsync();
    }
}
