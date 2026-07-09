using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Repository
{
    public interface ICargoAcceptanceRepository
    {
        Task<CargoAcceptance?> GetByIdAsync(int id);
        Task<CargoAcceptance?> GetByBookingIdAsync(int bookingId);
        Task<List<CargoAcceptance>> GetAllAsync(AcceptanceStatus? status = null);
        Task<AcceptanceSummaryDto> GetSummaryAsync();
        Task AddAsync(CargoAcceptance acceptance);
        Task SaveChangesAsync();
    }
}
