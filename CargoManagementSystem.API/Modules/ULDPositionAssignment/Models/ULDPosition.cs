using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.ULDPositionAssignment.Models
{
    public class ULDPosition
    {
        public int Id { get; set; }

        // e.g. P1L, P2R, P3C
        public string PositionCode { get; set; } = string.Empty;

        public ULDPositionType Position { get; set; }

        public decimal MaxWeight { get; set; }

        public bool IsOccupied { get; set; } = false;

        public int? ULDId { get; set; }

        public int AircraftId { get; set; }
    }
}
