using CargoManagementSystem.API.Modules.CargoTracking.Models;

namespace CargoManagementSystem.API.Modules.CargoTracking.Repository
{
    public interface ICargoTrackingRepository
    {
        Task<List<CargoTrackings>> GetByBookingIdAsync(int bookingId);
        Task<List<CargoTrackings>> GetByAWBNumberAsync(string awbNumber);
        Task<CargoTrackings?> GetLatestByBookingAsync(int bookingId);
        Task AddAsync(CargoTrackings tracking);
        Task SaveChangesAsync();
    }
}
