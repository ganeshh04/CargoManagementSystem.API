using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.FlightPlanner.DTOs;
using CargoManagementSystem.API.Modules.FlightPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Services
{
    public class FlightPlannerService
    {
        private readonly AppDbContext _context;

        public FlightPlannerService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<FlightPlan>
        CreatePlan(
            CreateFlightPlanDto request)
        {
            var flight =
                await _context.Flights
                .Include(x => x.Bookings)
                .Include(x => x.Aircraft)
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.FlightId);

            if (flight == null)
            {
                throw new Exception(
                    "Flight not found");
            }

            var totalWeight =
                flight.Bookings
                .Sum(x => x.Weight);

            var totalBookings =
                flight.Bookings.Count();

            var plan =
                new FlightPlan
                {
                    FlightId =
                        flight.Id,

                    PlannedWeight =
                        totalWeight,

                    TotalBookings =
                        totalBookings,

                    IsFinalized = false
                };

            _context.FlightPlans
                .Add(plan);

            await _context
                .SaveChangesAsync();

            return plan;
        }

        public async Task<string>
        FinalizePlan(int planId)
        {
            var plan =
                await _context
                .FlightPlans
                .FirstOrDefaultAsync(
                x => x.Id == planId);

            if (plan == null)
                return "Plan not found";

            plan.IsFinalized = true;

            await _context
                .SaveChangesAsync();

            return
                "Flight Plan Finalized";
        }
    }
}