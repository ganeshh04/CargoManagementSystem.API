namespace CargoManagementSystem.API.Modules.Notifications.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Title { get; set; }
            = string.Empty;

        public string Message { get; set; }
            = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;
    }
}