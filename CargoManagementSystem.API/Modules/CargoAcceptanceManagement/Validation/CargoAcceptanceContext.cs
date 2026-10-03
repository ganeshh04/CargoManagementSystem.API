using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation
{
    // Carries everything handlers need as it passes through the chain,
    // so each handler doesn't have to re-fetch data the previous one already loaded.
    public class CargoAcceptanceContext
    {
        public CargoAcceptanceDto Dto { get; }
        public Booking? Booking { get; set; }
        public CargoAcceptance? ExistingAcceptance { get; set; }

        public CargoAcceptanceContext(CargoAcceptanceDto dto)
        {
            Dto = dto;
        }
    }
}