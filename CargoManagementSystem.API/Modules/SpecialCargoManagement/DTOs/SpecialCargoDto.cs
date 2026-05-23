using CargoManagementSystem.API.Modules.SpecialCargoManagement.Models;

namespace CargoManagementSystem.API.Modules.SpecialCargoManagement.DTOs
{
    public class SpecialCargoDto
    {
        public int BookingId { get; set; }

        public SpecialCargoType
            CargoType
        { get; set; }

        public string
            HandlingInstructions
        { get; set; }

        public string
            StorageRequirement
        { get; set; }
    }
}