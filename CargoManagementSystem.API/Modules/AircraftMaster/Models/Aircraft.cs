namespace CargoManagementSystem.API.Modules.AircraftMaster.Models
{
    public class Aircraft
    {
        public int Id { get; set; }

        // Aircraft registration
        public string RegistrationNumber { get; set; }
            = string.Empty;

        // Boeing 777F / A330 / B747F
        public string AircraftType { get; set; }
            = string.Empty;

        // Main deck / lower deck layout
        public string CargoDeckLayout { get; set; }
            = string.Empty;

        // Weight limits
        public decimal MaxTakeoffWeight { get; set; }

        public decimal CargoCapacity { get; set; }

        // Dimensions
        public decimal Length { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public bool IsActive { get; set; }
            = true;
    }
}