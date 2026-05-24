using CargoManagementSystem.API.Modules
.ULDManagement.Models;

using System.ComponentModel
.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Models
{
    public class ULDPosition
    {
        public int Id { get; set; }

        public ULDPositionType
            Position
        { get; set; }

        public decimal MaxWeight
        { get; set; }

        public bool IsOccupied
        { get; set; }

        public int? ULDId
        { get; set; }

        [ForeignKey(
        nameof(ULDId))]
        public ULD ULD
        { get; set; }
    }
}