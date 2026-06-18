using CargoManagementSystem.API.Modules.DangerousGoods.Models;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Repository
{
    public interface IDangerousGoodsRepository
    {
        Task<DangerousGood?> GetByIdAsync(int id);
        Task<DangerousGood?> GetByBookingIdAsync(int bookingId);
        Task<List<DangerousGood>> GetAllAsync(bool? approved = null);
        Task AddAsync(DangerousGood dg);
        Task SaveChangesAsync();
    }
}
