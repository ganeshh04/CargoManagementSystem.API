using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.Warehouse.Models;

namespace CargoManagementSystem.API.Modules.Warehouse.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class CargoCheckInDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Storage location is required")]
        [StringLength(100)]
        public string StorageLocation { get; set; } = string.Empty;

        [StringLength(200)]
        public string? CheckedInBy { get; set; }

        // Override weight from booking if measured differently
        public decimal? ActualWeight { get; set; }

        public int? ActualPieces { get; set; }
    }

    public class DamageReportDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Damage remarks are required")]
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class UpdateStorageLocationDto
    {
        [Required]
        [StringLength(100)]
        public string StorageLocation { get; set; } = string.Empty;
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class WarehouseCargoResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string StorageLocation { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Pieces { get; set; }
        public bool IsScanned { get; set; }
        public bool IsDamaged { get; set; }
        public string? DamageRemarks { get; set; }
        public string CheckedInBy { get; set; } = string.Empty;
        public DateTime CheckInTime { get; set; }
        public DateTime? ScannedAt { get; set; }
        public DateTime? ReleaseTime { get; set; }

        public static WarehouseCargoResponseDto From(WarehouseCargo w) => new()
        {
            Id = w.Id,
            BookingId = w.BookingId,
            AWBNumber = w.Booking?.AWBNumber ?? string.Empty,
            CustomerName = w.Booking?.CustomerName ?? string.Empty,
            Origin = w.Booking?.Origin ?? string.Empty,
            Destination = w.Booking?.Destination ?? string.Empty,
            StorageLocation = w.StorageLocation,
            Status = w.Status.ToString(),
            Weight = w.Weight,
            Pieces = w.Pieces,
            IsScanned = w.IsScanned,
            IsDamaged = w.IsDamaged,
            DamageRemarks = w.DamageRemarks,
            CheckedInBy = w.CheckedInBy,
            CheckInTime = w.CheckInTime,
            ScannedAt = w.ScannedAt,
            ReleaseTime = w.ReleaseTime
        };
    }

    public class WarehouseSummaryDto
    {
        public int Total { get; set; }
        public int CheckedIn { get; set; }
        public int Scanned { get; set; }
        public int ReadyForLoading { get; set; }
        public int Released { get; set; }
        public int Damaged { get; set; }
        public int Missing { get; set; }
        public decimal TotalWeight { get; set; }
    }
}
