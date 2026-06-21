namespace CargoManagementSystem.API.Modules.PublicCapacity.DTOs
{
    public class PublicFlightCapacityDto
    {
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }

        // "Available" | "Limited" | "Full" — never the raw kg numbers.
        // See module README for why exact capacity isn't exposed publicly.
        public string AvailabilityStatus { get; set; } = string.Empty;
    }

    public class PublicCapacityResponseDto
    {
        public List<PublicFlightCapacityDto> Flights { get; set; } = new();

        // Proves to the visitor (and to us, while testing) that the
        // 30-second cache is actually working — this timestamp only
        // changes when the cache refreshes, not on every request.
        public DateTime LastUpdated { get; set; }
    }
}
