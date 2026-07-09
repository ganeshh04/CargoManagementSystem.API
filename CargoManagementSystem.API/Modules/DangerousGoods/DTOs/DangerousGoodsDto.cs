using System.ComponentModel.DataAnnotations;
using CargoManagementSystem.API.Modules.DangerousGoods.Models;

namespace CargoManagementSystem.API.Modules.DangerousGoods.DTOs
{
    // ── REQUEST DTOs ──────────────────────────────────────────────

    public class DangerousGoodsDto
    {
        [Required(ErrorMessage = "Booking ID is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "DG Classification is required")]
        public DGClassification Classification { get; set; }

        [Required(ErrorMessage = "UN Number is required")]
        [StringLength(10)]
        public string UNNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ProperShippingName { get; set; }

        [StringLength(5)]
        public string? PackingGroup { get; set; }

        [Range(0.001, 99999)]
        public decimal? NetQuantity { get; set; }

        [StringLength(100)]
        public string? PackageType { get; set; }

        [StringLength(500)]
        public string? PackagingInstruction { get; set; }

        [StringLength(500)]
        public string? Restrictions { get; set; }

        public bool DeclarationSigned { get; set; } = false;

        [StringLength(200)]
        public string? ApprovedBy { get; set; }
    }

    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class DangerousGoodsResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string UNNumber { get; set; } = string.Empty;
        public string ProperShippingName { get; set; } = string.Empty;
        public string Classification { get; set; } = string.Empty;
        public string PackingGroup { get; set; } = string.Empty;
        public decimal NetQuantity { get; set; }
        public string PackageType { get; set; } = string.Empty;
        public string PackagingInstruction { get; set; } = string.Empty;
        public string Restrictions { get; set; } = string.Empty;
        public bool Approved { get; set; }
        public string? RejectionReason { get; set; }
        public bool DeclarationSigned { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public static DangerousGoodsResponseDto From(DangerousGood d) => new()
        {
            Id = d.Id,
            BookingId = d.BookingId,
            AWBNumber = d.Booking?.AWBNumber ?? string.Empty,
            CustomerName = d.Booking?.CustomerName ?? string.Empty,
            UNNumber = d.UNNumber,
            ProperShippingName = d.ProperShippingName,
            Classification = d.Classification.ToString(),
            PackingGroup = d.PackingGroup,
            NetQuantity = d.NetQuantity,
            PackageType = d.PackageType,
            PackagingInstruction = d.PackagingInstruction,
            Restrictions = d.Restrictions,
            Approved = d.Approved,
            RejectionReason = d.RejectionReason,
            DeclarationSigned = d.DeclarationSigned,
            ApprovedBy = d.ApprovedBy,
            CreatedAt = d.CreatedAt
        };
    }
}
