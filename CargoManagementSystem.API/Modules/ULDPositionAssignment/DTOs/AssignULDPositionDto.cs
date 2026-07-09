using CargoManagementSystem.API.Modules.ULDPositionAssignment.Models;
using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.DTOs
{
    public class AssignULDPositionDto
    {
        [Required(ErrorMessage = "ULD ID is required")]
        public int ULDId { get; set; }

        [Required(ErrorMessage = "Position ID is required")]
        public int PositionId { get; set; }
    }
    public class CreateULDPositionDto
    {
        [Required(ErrorMessage = "Position type is required")]
        public ULDPositionType Position { get; set; }

        [StringLength(10)]
        public string? PositionCode { get; set; }

        [Required(ErrorMessage = "Aircraft ID is required")]
        public int AircraftId { get; set; }

        [Range(1, 99999, ErrorMessage = "Max weight must be greater than 0")]
        public decimal MaxWeight { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class ULDPositionResponseDto
    {
        public int Id { get; set; }
        public string PositionCode { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal MaxWeight { get; set; }
        public bool IsOccupied { get; set; }
        public int AircraftId { get; set; }
        public int? ULDId { get; set; }
        public string? ULDNumber { get; set; }
        public decimal? ULDCurrentWeight { get; set; }
        public decimal? AvailableWeight { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public static ULDPositionResponseDto From(ULDPosition p) => new()
        {
            Id = p.Id,
            PositionCode = p.PositionCode,
            Position = p.Position.ToString(),
            MaxWeight = p.MaxWeight,
            IsOccupied = p.IsOccupied,
            AircraftId = p.AircraftId,
            ULDId = p.ULDId,
            ULDNumber = p.ULD?.ULDNumber,
            ULDCurrentWeight = p.ULD?.CurrentWeight,
            AvailableWeight = p.IsOccupied ? 0 : p.MaxWeight,
            AssignedAt = p.AssignedAt,
            CreatedAt = p.CreatedAt
        };
    }

    public class ULDPositionSummaryDto
    {
        public int TotalPositions { get; set; }
        public int OccupiedPositions { get; set; }
        public int AvailablePositions { get; set; }
        public decimal OccupancyPct { get; set; }
        public decimal TotalMaxWeight { get; set; }
        public decimal TotalLoadedWeight { get; set; }
    }

}