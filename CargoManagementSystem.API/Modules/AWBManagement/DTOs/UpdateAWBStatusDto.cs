using CargoManagementSystem.API.Modules.AWBManagement.Models;

namespace CargoManagementSystem.API.Modules.AWBManagement.DTOs
{
    public class UpdateAWBStatusDto
    {
        public int AWBId { get; set; }

        public AWBStatus Status { get; set; }
    }
}