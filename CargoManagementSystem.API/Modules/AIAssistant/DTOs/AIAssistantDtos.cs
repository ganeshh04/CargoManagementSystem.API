namespace CargoManagementSystem.API.Modules.AIAssistant.DTOs
{
    public class AIAssistantRequestDto
    {
        public string Message { get; set; }
        public string? AwbNumber { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public decimal? WeightKg { get; set; }


    }
    public class AIAssistantResponseDto
    {
        public string Reply { get; set; }
        public string DataUsed { get; set; }
    }
}
