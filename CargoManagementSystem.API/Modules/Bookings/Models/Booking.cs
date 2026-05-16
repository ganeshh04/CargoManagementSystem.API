using CargoManagementSystem.API.Modules.Authentication.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.Bookings.Models
{
    public class Booking
    {
        public Guid Id { get; set; }

        [Required]
        public string AWBNumber { get; set; } = string.Empty;

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string Origin { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;

        public decimal Weight { get; set; }

        public BookingStatus BookingStatus { get; set; }
            = BookingStatus.Pending;

        public DateTime BookingDate { get; set; }
            = DateTime.UtcNow;

        // Created by logged in user
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}