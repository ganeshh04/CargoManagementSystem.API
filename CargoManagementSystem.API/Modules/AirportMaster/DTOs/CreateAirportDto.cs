using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.AirportMaster.Models;

namespace CargoManagementSystem.API.Modules.AirportMaster.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateAirportDto
    {
        [Required(ErrorMessage = "Airport code is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Airport code must be exactly 3 letters e.g. KUL")]
        public string AirportCode { get; set; } = string.Empty;

        [StringLength(4, MinimumLength = 4, ErrorMessage = "ICAO code must be exactly 4 letters e.g. WMKK")]
        public string? ICAOCode { get; set; }

        [Required(ErrorMessage = "Airport name is required")]
        [StringLength(200)]
        public string AirportName { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [StringLength(2)]
        public string? CountryCode { get; set; }

        public string? TimeZone { get; set; }

        public string? UTCOffset { get; set; }

        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public decimal? Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public decimal? Longitude { get; set; }

        public bool HasCargoFacility { get; set; } = true;
    }

    public class UpdateAirportDto
    {
        [StringLength(4)]
        public string? ICAOCode { get; set; }

        [StringLength(200)]
        public string? AirportName { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(2)]
        public string? CountryCode { get; set; }

        public string? TimeZone { get; set; }

        public string? UTCOffset { get; set; }

        [Range(-90, 90)]
        public decimal? Latitude { get; set; }

        [Range(-180, 180)]
        public decimal? Longitude { get; set; }

        public bool? HasCargoFacility { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class AirportResponseDto
    {
        public int Id { get; set; }
        public string AirportCode { get; set; } = string.Empty;
        public string ICAOCode { get; set; } = string.Empty;
        public string AirportName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string TimeZone { get; set; } = string.Empty;
        public string UTCOffset { get; set; } = string.Empty;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public bool HasCargoFacility { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public static AirportResponseDto From(Airport a) => new()
        {
            Id = a.Id,
            AirportCode = a.AirportCode,
            ICAOCode = a.ICAOCode,
            AirportName = a.AirportName,
            City = a.City,
            Country = a.Country,
            CountryCode = a.CountryCode,
            TimeZone = a.TimeZone,
            UTCOffset = a.UTCOffset,
            Latitude = a.Latitude,
            Longitude = a.Longitude,
            HasCargoFacility = a.HasCargoFacility,
            IsActive = a.IsActive,
            CreatedAt = a.CreatedAt
        };
    }

    public class AirportSummaryDto
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int WithCargoFacility { get; set; }
        public int TotalCountries { get; set; }
    }
}
