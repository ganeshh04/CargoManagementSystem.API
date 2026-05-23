using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.WeightBalance.Models
{
    public class AircraftZone
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; }

        public string ZoneName { get; set; }
            = string.Empty;

        public decimal MaxWeight { get; set; }

        public decimal CurrentWeight { get; set; }
    }
}