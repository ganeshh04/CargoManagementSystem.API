using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.Bookings.Builders
{
    public class BookingBuilder
    {
        private string? _customerName;
        private int? _customerId;
        private string? _origin;
        private string? _destination;
        private decimal _weight;
        private int _pieces = 1;
        private string? _cargoType;
        private string? _description;
        private decimal _shippingCost;
        private int? _flightId;
        private int? _uldId;
        private int _userId;
        private ShippingSpeed _shippingSpeed = ShippingSpeed.Standard;

        public BookingBuilder WithCustomer(string customerName, int? customerId)
        {
            _customerName = customerName;
            _customerId = customerId == 0 ? null : customerId;
            return this;
        }

        public BookingBuilder WithRoute(string origin, string destination)
        {
            // Same normalization your inline code already did
            _origin = origin?.Trim().ToUpper();
            _destination = destination?.Trim().ToUpper();
            return this;
        }

        public BookingBuilder WithCargo(decimal weight, int pieces, string? cargoType, string? description)
        {
            _weight = weight;
            _pieces = pieces;
            _cargoType = cargoType;
            _description = description;
            return this;
        }

        public BookingBuilder WithShippingCost(decimal shippingCost)
        {
            _shippingCost = shippingCost;
            return this;
        }

        public BookingBuilder WithFlight(int? flightId)
        {
            _flightId = flightId == 0 ? null : flightId;
            return this;
        }

        public BookingBuilder WithULD(int? uldId)
        {
            _uldId = uldId == 0 ? null : uldId;
            return this;
        }

        public BookingBuilder WithUser(int userId)
        {
            _userId = userId;
            return this;
        }

        public BookingBuilder WithShippingSpeed(ShippingSpeed speed)
        {
            _shippingSpeed = speed;
            return this;
        }

        public Booking Build()
        {
            // Enforce required fields — can't silently produce a half-valid Booking
            if (string.IsNullOrWhiteSpace(_customerName))
                throw new InvalidOperationException("Customer name is required to build a Booking.");

            if (string.IsNullOrWhiteSpace(_origin) || string.IsNullOrWhiteSpace(_destination))
                throw new InvalidOperationException("Origin and Destination are required to build a Booking.");

            if (_weight <= 0)
                throw new InvalidOperationException("Weight must be greater than 0 to build a Booking.");

            return new Booking
            {
                AWBNumber = GenerateAWBNumber(),
                CustomerName = _customerName,
                CustomerId = _customerId,
                Origin = _origin,
                Destination = _destination,
                Weight = _weight,
                Pieces = _pieces,
                CargoType = _cargoType,
                Description = _description,
                ShippingCost = _shippingCost,
                BookingStatus = BookingStatus.Pending,
                BookingDate = DateTime.UtcNow,
                UserId = _userId,
                FlightId = _flightId,
                ULDId = _uldId,
                ShippingSpeed = _shippingSpeed
            };
        }

        private static string GenerateAWBNumber()
        {
            return $"232-{new Random().Next(10000000, 99999999)}";
        }
    }
}