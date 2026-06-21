using CargoManagementSystem.API.Modules.Authentication.Models;

namespace CargoManagementSystem.API.Modules.Authentication.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetAllAsync(Role? role = null, bool? isActive = null);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);
        Task SaveChangesAsync();
    }
}
