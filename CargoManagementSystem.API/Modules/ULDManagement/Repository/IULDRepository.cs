using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Models;

namespace CargoManagementSystem.API.Modules.ULDManagement.Repository
{
    public interface IULDRepository
    {
        Task<ULD?> GetByIdAsync(int id);
        Task<ULD?> GetByULDNumberAsync(string uldNumber);
        Task<List<ULD>> GetAllAsync(
            ULDStatus? status = null,
            int? flightId = null);
        Task<List<ULD>> GetAvailableAsync();
        Task<ULDSummaryDto> GetSummaryAsync();
        Task AddAsync(ULD uld);
        Task SaveChangesAsync();
    }
}
