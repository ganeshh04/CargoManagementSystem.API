using CargoManagementSystem.API.Modules.FlightManagement.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Models
{
    public class FlightPlan
    {
        public int Id { get; set; }

        public int FlightId { get; set; }

        [ForeignKey(nameof(FlightId))]
        public Flight Flight { get; set; }

        public decimal PlannedWeight { get; set; }

        public int TotalBookings { get; set; }

        public bool IsFinalized { get; set; }

        public DateTime PlanDate { get; set; }
            = DateTime.UtcNow;
    }
}