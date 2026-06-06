using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Models
{
    public class Aircraft
    {
        public int Id { get; set; }

        // e.g. 9M-MRO, AP-BHO
        [Required]
        [StringLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        // Boeing 777F / A330F / B747F
        [Required]
        [StringLength(50)]
        public string AircraftType { get; set; } = string.Empty;

        // Main deck / lower deck layout
        public string CargoDeckLayout { get; set; } = string.Empty;

        // IATA aircraft code e.g. 77F, 333
        public string IATACode { get; set; } = string.Empty;

        // Manufacturer: Boeing / Airbus
        public string Manufacturer { get; set; } = string.Empty;

        // Weight limits (kg)
        [Range(1, 999999)]
        public decimal MaxTakeoffWeight { get; set; }

        [Range(1, 999999)]
        public decimal CargoCapacity { get; set; }

        // Max payload (kg)
        public decimal MaxPayload { get; set; }

        // Dimensions (meters)
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }

        // Number of ULD positions
        public int ULDPositions { get; set; }

        // Year manufactured
        public int? YearManufactured { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
