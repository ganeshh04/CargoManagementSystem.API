using CargoManagementSystem.API.Modules.ULDPositionAssignment.DTOs;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Models;

namespace CargoManagementSystem.API.Modules.ULDPositionAssignment.Repository
{
    public interface IULDPositionRepository
    {
        Task<ULDPosition?> GetByIdAsync(int id);
        Task<List<ULDPosition>> GetAllAsync(int? aircraftId = null, bool? isOccupied = null);
        Task<List<ULDPosition>> GetAvailableAsync(int aircraftId);
        Task<ULDPositionSummaryDto> GetSummaryAsync(int? aircraftId = null);
        Task AddAsync(ULDPosition position);
        Task SaveChangesAsync();
    }
}
