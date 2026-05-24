namespace CargoManagementSystem.API.Modules.WeightBalanceManagement.DTOs
{
    public class LoadSheetDto
    {
        public string FlightNumber { get; set; }

        public decimal ZoneAWeight { get; set; }

        public decimal ZoneBWeight { get; set; }

        public decimal ZoneCWeight { get; set; }

        public decimal TotalWeight { get; set; }

        public bool FlightReady { get; set; }
    }
}