using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Repository
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByCodeAsync(string code);
        Task<List<Customer>> GetAllAsync(bool? isActive = null, string? customerType = null);
        Task<List<CustomerShipmentDto>> GetShipmentHistoryAsync(int customerId);
        Task<CustomerSummaryDto> GetSummaryAsync();
        Task AddAsync(Customer customer);
        Task SaveChangesAsync();
    }
}
