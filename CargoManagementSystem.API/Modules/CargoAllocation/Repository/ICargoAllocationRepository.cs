using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAllocation.DTOs;

namespace CargoManagementSystem.API.Modules.CargoAllocation.Repository
{
    public interface ICargoAllocationRepository
    {
        Task<List<Booking>> GetAllocatedAsync(int? flightId = null);
        Task<List<Booking>> GetUnallocatedAsync();
        Task<AllocationSummaryDto> GetSummaryAsync();
        Task SaveChangesAsync();
    }
}
