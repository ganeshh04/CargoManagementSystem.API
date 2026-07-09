using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Models;

namespace CargoManagementSystem.API.Modules.Warehouse.Repository
{
    public interface IWarehouseRepository
    {
        Task<WarehouseCargo?> GetByIdAsync(int id);
        Task<WarehouseCargo?> GetByBookingIdAsync(int bookingId);
        Task<List<WarehouseCargo>> GetAllAsync(WarehouseStatus? status = null);
        Task<WarehouseSummaryDto> GetSummaryAsync();
        Task AddAsync(WarehouseCargo cargo);
        Task SaveChangesAsync();
    }
}
