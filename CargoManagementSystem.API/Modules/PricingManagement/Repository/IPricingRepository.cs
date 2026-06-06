using CargoManagementSystem.API.Modules.PricingManagement.Models;

namespace CargoManagementSystem.API.Modules.PricingManagement.Repository
{
    public interface IPricingRepository
    {
        Task<Pricing?> GetByIdAsync(int id);
        Task<Pricing?> GetByBookingIdAsync(int bookingId);
        Task<List<Pricing>> GetAllAsync();
        Task AddAsync(Pricing pricing);
        Task SaveChangesAsync();
    }
}
