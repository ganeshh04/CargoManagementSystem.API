namespace CargoManagementSystem.API.Modules.AircraftMaster.Models
{
    public class Aircraft
    {
        public int Id { get; set; }

        // e.g. AP-BHO
        public string RegistrationNumber { get; set; } = string.Empty;

        // Boeing 777F / A330F / B747F
        public string AircraftType { get; set; } = string.Empty;

        // Main deck / lower deck layout
        public string CargoDeckLayout { get; set; } = string.Empty;

        // Weight limits (kg)
        public decimal MaxTakeoffWeight { get; set; }

        // ✅ Renamed from CargoCapacity → MaxCargoCapacity (used in WeightBalanceService)
        public decimal MaxCargoCapacity { get; set; }

        // Dimensions (meters)
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }

        // Number of ULD positions
        public int ULDPositions { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
