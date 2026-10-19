using System.Text.Json;
using System.Text.Json.Serialization;
using CargoManagementSystem.API.Modules.DangerousGoods.DTOs;
using CargoManagementSystem.API.Modules.DangerousGoods.Services;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers
{
    public class DangerousGoodsRegistrationHandler : ICargoRegistrationHandler
    {
        private readonly DangerousGoodsService _dgService;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public DangerousGoodsRegistrationHandler(DangerousGoodsService dgService)
        {
            _dgService = dgService;
        }

        public async Task<object> RegisterAsync(int bookingId, JsonElement payload)
        {
            var dto = payload.Deserialize<DangerousGoodsDto>(_jsonOptions)
                ?? throw new InvalidOperationException("Invalid dangerous goods payload.");
            dto.BookingId = bookingId;

            return await _dgService.Create(dto);
        }
    }
}