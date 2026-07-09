using CargoManagementSystem.API.Modules.AWBManagement.Models;

namespace CargoManagementSystem.API.Modules.AWBManagement.Repository
{
    public interface IAWBRepository
    {
        Task<AWB?> GetByIdAsync(int id);
        Task<AWB?> GetByAWBNumberAsync(string awbNumber);
        Task<AWB?> GetByBookingIdAsync(int bookingId);
        Task<List<AWB>> GetAllAsync(AWBStatus? status = null);
        Task AddAsync(AWB awb);
        Task SaveChangesAsync();
    }
}
