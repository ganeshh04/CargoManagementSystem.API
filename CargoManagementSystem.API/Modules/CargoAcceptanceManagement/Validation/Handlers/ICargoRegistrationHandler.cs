using System.Text.Json;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers
{
    public interface ICargoRegistrationHandler
    {
        Task<object> RegisterAsync(int bookingId, JsonElement payload);
    }
}