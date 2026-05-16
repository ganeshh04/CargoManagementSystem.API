namespace CargoManagementSystem.API.Modules.ULDManagement.DTOs
{
    public class CreateULDDto
    {
        public string ULDNumber { get; set; }

        public string ULDType { get; set; }

        public decimal MaxWeight { get; set; }
    }
}