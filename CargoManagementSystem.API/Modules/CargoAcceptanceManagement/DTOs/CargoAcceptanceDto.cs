namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs
{
    public class CargoAcceptanceDto
    {
        public int BookingId { get; set; }

        public bool SecurityChecked
        { get; set; }

        public bool CargoScreened
        { get; set; }

        public bool DangerousGoodsValidated
        { get; set; }

        public bool PackagingVerified
        { get; set; }

        public bool DocumentationVerified
        { get; set; }

        public string Remarks { get; set; }
    }
}