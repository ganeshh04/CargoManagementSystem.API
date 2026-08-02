using CargoManagementSystem.API.Modules.Notifications.Models;
using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.Notifications.DTOs
{
    public class CreateNotificationDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public NotificationType Type { get; set; } = NotificationType.Info;

        [StringLength(200)]
        public string? Link { get; set; }

        [StringLength(50)]
        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }
    }

    public class BroadcastNotificationDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public NotificationType Type { get; set; } = NotificationType.Info;

        public string? Role { get; set; }
    }
}