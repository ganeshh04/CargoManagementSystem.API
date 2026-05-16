using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.FlightManagement.Models
{
    public class Aircraft
    {
        public int Id { get; set; }

        [Required]
        public string AircraftCode { get; set; }
            = string.Empty;

        [Required]
        public string AircraftName { get; set; }
            = string.Empty;

        // Total cargo capacity in KG
        public decimal CargoCapacity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}