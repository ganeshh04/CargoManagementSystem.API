using CargoManagementSystem.API.Common.Results;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.Bookings.Repository
{
    /// <summary>
    /// Repository interface for Booking data access.
    /// Keeps database queries out of the service layer.
    /// </summary>
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(int id);
        Task<Booking?> GetByAWBNumberAsync(string awbNumber);
        Task<PagedResult<Booking>> GetAllAsync(
            int page = 1,
            int pageSize = 20,
            string? status = null,
            string? search = null,
            int? flightId = null,
            int? customerId = null,
            DateTime? from = null,
            DateTime? to = null);
        Task<List<Booking>> GetByCustomerAsync(int customerId);
        Task<List<Booking>> GetByFlightAsync(int flightId);
        Task<List<Booking>> GetPendingOlderThanAsync(DateTime cutoff);
        Task<BookingSummaryDto> GetSummaryAsync();
        Task AddAsync(Booking booking);
        Task SaveChangesAsync();
    }
}
