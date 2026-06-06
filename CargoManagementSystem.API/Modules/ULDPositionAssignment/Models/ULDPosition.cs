using CargoManagementSystem.API.Modules
.ULDManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel
.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Models
{
    public class ULDPosition
    {
        public int Id { get; set; }

        // Position code e.g. P1L, P2R, LDA
        [StringLength(10)]
        public string PositionCode { get; set; } = string.Empty;

        public ULDPositionType Position { get; set; }

        // Max weight this position can hold (kg)
        [Range(1, 99999)]
        public decimal MaxWeight { get; set; }

        public bool IsOccupied { get; set; } = false;

        // Which aircraft this position belongs to
        public int AircraftId { get; set; }

        // ULD currently assigned to this position
        public int? ULDId { get; set; }

        [ForeignKey(nameof(ULDId))]
        public ULD? ULD { get; set; }

        public DateTime? AssignedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}