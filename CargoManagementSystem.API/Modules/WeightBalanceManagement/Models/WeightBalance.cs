using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.WeightBalanceManagement.Models
{
    public class WeightBalance
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; }

        public decimal ZoneAWeight { get; set; }

        public decimal ZoneBWeight { get; set; }

        public decimal ZoneCWeight { get; set; }

        public decimal TotalWeight { get; set; }

        public bool IsBalanced { get; set; }

        public bool FlightReady { get; set; }

        public DateTime CreatedDate
        { get; set; }
        = DateTime.UtcNow;
    }
}