using CargoManagementSystem.API.Modules.Bookings.Models;
using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.Bookings.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateBookingDto
    {
        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        public int? CustomerId { get; set; }

        [Required(ErrorMessage = "Origin is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. KHI")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use 3-letter IATA code e.g. DXB")]
        public string Destination { get; set; } = string.Empty;

        public decimal Weight { get; set; }

        [Range(1, 9999)]
        public int Pieces { get; set; } = 1;

        public string? CargoType { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public decimal ShippingCost { get; set; }

        public int? FlightId { get; set; }

        public ShippingSpeed ShippingSpeed { get; set; } = ShippingSpeed.Standard;
        public int? ULDId { get; set; }
    }

    public class UpdateBookingDto
    {
        public BookingStatus BookingStatus { get; set; }
    }

    public class AssignFlightDto
    {
        [Required]
        public int FlightId { get; set; }

        public int? ULDId { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Pieces { get; set; }
        public string? CargoType { get; set; }
        public string? Description { get; set; }
        public decimal ShippingCost { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }

        // Nested info
        public string? FlightNumber { get; set; }
        public string? ULDNumber { get; set; }
        public string? CustomerEmail { get; set; }
        public decimal? TotalAmount { get; set; }
        public string ShippingSpeed { get; set; } = string.Empty;

        public static BookingResponseDto From(Booking b) => new()
        {
            Id = b.Id,
            AWBNumber = b.AWBNumber,
            CustomerName = b.CustomerName,
            Origin = b.Origin,
            Destination = b.Destination,
            Weight = b.Weight,
            Pieces = b.Pieces,
            CargoType = b.CargoType,
            Description = b.Description,
            ShippingCost = b.ShippingCost,
            Status = b.BookingStatus.ToString(),
            BookingDate = b.BookingDate,
            FlightNumber = b.Flight?.FlightNumber,
            ULDNumber = b.ULD?.ULDNumber,
            CustomerEmail = b.Customer?.Email,
            TotalAmount = b.Pricing?.TotalAmount,
            ShippingSpeed = b.ShippingSpeed.ToString()
        };
    }

    public class BookingSummaryDto
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Confirmed { get; set; }
        public int AssignedToFlight { get; set; }
        public int InTransit { get; set; }
        public int Delivered { get; set; }
        public int Cancelled { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
