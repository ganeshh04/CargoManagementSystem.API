namespace CargoManagementSystem.API.Modules.AircraftMaster.DTOs
{
    public class CreateAircraftDto
    {
        public string RegistrationNumber { get; set; }

        public string AircraftType { get; set; }

        public string CargoDeckLayout { get; set; }

        public decimal MaxTakeoffWeight { get; set; }

        public decimal CargoCapacity { get; set; }

        public decimal Length { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }
    }
}