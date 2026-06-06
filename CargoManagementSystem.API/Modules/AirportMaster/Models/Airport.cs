using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.AirportMaster.Models
{
    public class Airport
    {
        public int Id { get; set; }

        // IATA code e.g. KUL, DXB, LHR
        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string AirportCode { get; set; } = string.Empty;

        // ICAO code e.g. WMKK, OMDB
        [StringLength(4)]
        public string ICAOCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string AirportName { get; set; } = string.Empty;

        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        // ISO country code e.g. MY, AE, GB
        [StringLength(2)]
        public string CountryCode { get; set; } = string.Empty;

        // Asia/Kuala_Lumpur, Europe/London
        public string TimeZone { get; set; } = string.Empty;

        // UTC offset e.g. +08:00
        public string UTCOffset { get; set; } = string.Empty;

        // Latitude & Longitude
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        // Does this airport support cargo operations
        public bool HasCargoFacility { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
