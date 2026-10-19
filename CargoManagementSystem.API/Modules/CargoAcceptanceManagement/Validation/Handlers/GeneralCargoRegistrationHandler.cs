using System.Text.Json;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers
{
    public class GeneralCargoRegistrationHandler : ICargoRegistrationHandler
    {
        public Task<object> RegisterAsync(int bookingId, JsonElement payload)
        {
            // General cargo has no extra registration step —
            // it just flows through the normal CargoAcceptance process.
            return Task.FromResult<object>(new
            {
                message = $"Booking {bookingId} requires no special cargo registration."
            });
        }
    }
}