using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;

namespace CargoManagementSystem.API.Modules.AircraftMaster.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CreateAircraftDto
    {
        [Required(ErrorMessage = "Registration number is required")]
        [StringLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aircraft type is required")]
        [StringLength(50)]
        public string AircraftType { get; set; } = string.Empty;

        public string CargoDeckLayout { get; set; } = string.Empty;

        public string IATACode { get; set; } = string.Empty;

        public string Manufacturer { get; set; } = string.Empty;

        [Range(1, 999999, ErrorMessage = "Max takeoff weight must be greater than 0")]
        public decimal MaxTakeoffWeight { get; set; }

        [Range(1, 999999, ErrorMessage = "Cargo capacity must be greater than 0")]
        public decimal CargoCapacity { get; set; }

        public decimal MaxPayload { get; set; }

        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }

        public int ULDPositions { get; set; }

        public int? YearManufactured { get; set; }
    }

    public class UpdateAircraftDto
    {
        [StringLength(50)]
        public string? AircraftType { get; set; }

        public string? CargoDeckLayout { get; set; }

        public string? IATACode { get; set; }

        public string? Manufacturer { get; set; }

        [Range(1, 999999)]
        public decimal? MaxTakeoffWeight { get; set; }

        [Range(1, 999999)]
        public decimal? CargoCapacity { get; set; }

        public decimal? MaxPayload { get; set; }

        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }

        public int? ULDPositions { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class AircraftResponseDto
    {
        public int Id { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;
        public string AircraftType { get; set; } = string.Empty;
        public string CargoDeckLayout { get; set; } = string.Empty;
        public string IATACode { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public decimal MaxTakeoffWeight { get; set; }
        public decimal CargoCapacity { get; set; }
        public decimal MaxPayload { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int ULDPositions { get; set; }
        public int? YearManufactured { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public static AircraftResponseDto From(Aircraft a) => new()
        {
            Id = a.Id,
            RegistrationNumber = a.RegistrationNumber,
            AircraftType = a.AircraftType,
            CargoDeckLayout = a.CargoDeckLayout,
            IATACode = a.IATACode,
            Manufacturer = a.Manufacturer,
            MaxTakeoffWeight = a.MaxTakeoffWeight,
            CargoCapacity = a.CargoCapacity,
            MaxPayload = a.MaxPayload,
            Length = a.Length,
            Width = a.Width,
            Height = a.Height,
            ULDPositions = a.ULDPositions,
            YearManufactured = a.YearManufactured,
            IsActive = a.IsActive,
            CreatedAt = a.CreatedAt
        };
    }

    public class AircraftSummaryDto
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public decimal TotalCargoCapacity { get; set; }
        public decimal AverageCargoCapacity { get; set; }
    }
}
