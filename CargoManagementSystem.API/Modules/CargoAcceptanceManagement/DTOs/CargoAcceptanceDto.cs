using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CargoAcceptanceDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        // IATA acceptance checklist
        public bool SecurityChecked { get; set; }

        public bool CargoScreened { get; set; }

        public bool DangerousGoodsValidated { get; set; }

        public bool PackagingVerified { get; set; }

        public bool DocumentationVerified { get; set; }

        // Actual measurements at acceptance
        [Range(0.1, 99999, ErrorMessage = "Actual weight must be greater than 0")]
        public decimal ActualWeight { get; set; }

        [Range(1, 9999, ErrorMessage = "Actual pieces must be at least 1")]
        public int ActualPieces { get; set; } = 1;

        [StringLength(100)]
        public string? Condition { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        [StringLength(200)]
        public string? AcceptedBy { get; set; }

        [StringLength(200)]
        public string? AcceptanceLocation { get; set; }
    }

    public class UpdateAcceptanceStatusDto
    {
        [Required]
        public AcceptanceStatus Status { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class CargoAcceptanceResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        // Measurements
        public decimal BookedWeight { get; set; }
        public decimal ActualWeight { get; set; }
        public decimal WeightVariance { get; set; }
        public int BookedPieces { get; set; }
        public int ActualPieces { get; set; }

        // Checklist
        public bool SecurityChecked { get; set; }
        public bool CargoScreened { get; set; }
        public bool DangerousGoodsValidated { get; set; }
        public bool PackagingVerified { get; set; }
        public bool DocumentationVerified { get; set; }
        public int ChecklistScore { get; set; }

        public string? Condition { get; set; }
        public string? Remarks { get; set; }
        public string? RejectionReason { get; set; }
        public string AcceptedBy { get; set; } = string.Empty;
        public string AcceptanceLocation { get; set; } = string.Empty;
        public DateTime AcceptedAt { get; set; }

        public static CargoAcceptanceResponseDto From(CargoAcceptance a) => new()
        {
            Id = a.Id,
            BookingId = a.BookingId,
            AWBNumber = a.Booking?.AWBNumber ?? string.Empty,
            CustomerName = a.Booking?.CustomerName ?? string.Empty,
            Status = a.Status.ToString(),
            BookedWeight = a.Booking?.Weight ?? 0,
            ActualWeight = a.ActualWeight,
            WeightVariance = a.ActualWeight - (a.Booking?.Weight ?? 0),
            BookedPieces = a.Booking?.Pieces ?? 0,
            ActualPieces = a.ActualPieces,
            SecurityChecked = a.SecurityChecked,
            CargoScreened = a.CargoScreened,
            DangerousGoodsValidated = a.DangerousGoodsValidated,
            PackagingVerified = a.PackagingVerified,
            DocumentationVerified = a.DocumentationVerified,
            ChecklistScore = new[] {
                a.SecurityChecked,
                a.CargoScreened,
                a.DangerousGoodsValidated,
                a.PackagingVerified,
                a.DocumentationVerified
            }.Count(x => x),
            Condition = a.Condition,
            Remarks = a.Remarks,
            RejectionReason = a.RejectionReason,
            AcceptedBy = a.AcceptedBy,
            AcceptanceLocation = a.AcceptanceLocation,
            AcceptedAt = a.AcceptedAt
        };
    }

    public class AcceptanceSummaryDto
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Accepted { get; set; }
        public int Rejected { get; set; }
        public int PartialAcceptance { get; set; }
        public int OnHold { get; set; }
        public decimal AcceptanceRate { get; set; }
    }
}
