namespace CargoManagementSystem.API.Modules.Bookings.Models
{
    public class BookingCommandLog
    {
        public int Id { get; set; }

        // Deliberately NO foreign key / navigation: an audit log should
        // survive even if the booking row is ever deleted.
        public int BookingId { get; set; }

        public string CommandType { get; set; } = string.Empty;   // "CancelBooking"

        // The state needed to reverse the command
        public BookingStatus PreviousStatus { get; set; }
        public int? FlightId { get; set; }
        public decimal WeightRestored { get; set; }

        public int ExecutedByUserId { get; set; }
        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UndoneAt { get; set; }
        public int? UndoneByUserId { get; set; }
    }
}