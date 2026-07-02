namespace CargoManagementSystem.API.Modules.PublicTracking.DTOs
{
    public class PublicTrackingEventDto
    {
        public string Status { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string EventTime { get; set; } = string.Empty;
    }
    public class PublicTrackingResponseDto
    {
        public string AwbNumber { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }

        public List<PublicTrackingEventDto> Timeline=new();
    }
}
