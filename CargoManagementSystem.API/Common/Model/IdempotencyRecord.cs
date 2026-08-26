namespace CargoManagementSystem.API.Common.Models
{
    public class IdempotencyRecord
    {
        public string Key { get; set; } = string.Empty;
        public string RequestHash { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);
    }
}