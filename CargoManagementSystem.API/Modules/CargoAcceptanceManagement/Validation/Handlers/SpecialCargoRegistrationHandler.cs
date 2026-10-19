using System.Text.Json;
using System.Text.Json.Serialization;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.DTOs;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Services;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers
{
    public class SpecialCargoRegistrationHandler : ICargoRegistrationHandler
    {
        private readonly SpecialCargoService _specialCargoService;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public SpecialCargoRegistrationHandler(SpecialCargoService specialCargoService)
        {
            _specialCargoService = specialCargoService;
        }

        public async Task<object> RegisterAsync(int bookingId, JsonElement payload)
        {
            var dto = payload.Deserialize<SpecialCargoDto>(_jsonOptions)
                ?? throw new InvalidOperationException("Invalid special cargo payload.");
            dto.BookingId = bookingId;

            return await _specialCargoService.Create(dto);
        }
    }
}