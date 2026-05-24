namespace CargoManagementSystem.API.Modules.WeightBalanceManagement.DTOs
{
    public class BalanceResultDto
    {
        public decimal FrontWeight { get; set; }

        public decimal MiddleWeight { get; set; }

        public decimal RearWeight { get; set; }

        public bool IsBalanced { get; set; }

        public string Message { get; set; }
    }
}