namespace CargoManagementSystem.API.Modules.RevenueManagement.DTOs
{
    public class CargoProfitabilityDto
    {
        public string AWBNumber { get; set; }

        public decimal Revenue { get; set; }

        public decimal EstimatedCost { get; set; }

        public decimal Profit { get; set; }
    }
}