using CargoManagementSystem.API.Common.Events;

namespace CargoManagementSystem.API.Modules.Bookings.Events
{
    public class BookingCreatedEvent : IDomainEvent
    {
        public int BookingId { get; }
        public string AWBNumber { get; }
        public string CustomerName { get; }
        public string Origin { get; }
        public string Destination { get; }
        public decimal Weight { get; }

        public BookingCreatedEvent(
            int bookingId, string awbNumber, string customerName,
            string origin, string destination, decimal weight)
        {
            BookingId = bookingId;
            AWBNumber = awbNumber;
            CustomerName = customerName;
            Origin = origin;
            Destination = destination;
            Weight = weight;
        }
    }
}