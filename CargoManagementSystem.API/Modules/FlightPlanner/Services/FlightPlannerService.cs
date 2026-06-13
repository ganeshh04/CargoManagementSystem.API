using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightPlanner.DTOs;
using CargoManagementSystem.API.Modules.FlightPlanner.Models;
using CargoManagementSystem.API.Modules.FlightPlanner.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Services
{
    public class FlightPlannerService
    {
        private readonly IFlightPlanRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<FlightPlannerService> _logger;

        public FlightPlannerService(
            IFlightPlanRepository repo,
            AppDbContext context,
            ILogger<FlightPlannerService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE PLAN ───────────────────────────────────────────

        public async Task<FlightPlan> CreatePlan(CreateFlightPlanDto dto)
        {
            // Load flight with all bookings and aircraft
            var flight = await _context.Flights
                .Include(x => x.Aircraft)
                .Include(x => x.Bookings)
                .FirstOrDefaultAsync(x => x.Id == dto.FlightId)
                ?? throw new NotFoundException("Flight", dto.FlightId);

            if (flight.Status == FlightStatus.Cancelled)
                throw new BusinessException(
                    $"Cannot create plan for cancelled flight {flight.FlightNumber}.");

            if (flight.Status == FlightStatus.Arrived)
                throw new BusinessException(
                    $"Flight {flight.FlightNumber} has already arrived.");

            // Check if plan already exists
            var existing = await _repo.GetByFlightIdAsync(dto.FlightId);
            if (existing != null)
                throw new ConflictException(
                    $"A flight plan already exists for Flight {flight.FlightNumber}. " +
                    $"Plan ID: {existing.Id}.");

            // Calculate cargo summary from active bookings
            var activeBookings = flight.Bookings
                .Where(b => b.BookingStatus != BookingStatus.Cancelled &&
                            b.BookingStatus != BookingStatus.Expired)
                .ToList();

            decimal totalWeight = activeBookings.Sum(x => x.Weight);

            // Distribute weight across zones (approx 33% each)
            decimal fwdWeight = Math.Round(totalWeight * 0.33m, 2);
            decimal midWeight = Math.Round(totalWeight * 0.34m, 2);
            decimal aftWeight = Math.Round(totalWeight * 0.33m, 2);

            // IATA balance check: max 10% variance
            decimal avg = totalWeight / 3;
            decimal tolerance = avg * 0.10m;
            bool isBalanced = Math.Abs(fwdWeight - avg) <= tolerance &&
                                Math.Abs(midWeight - avg) <= tolerance &&
                                Math.Abs(aftWeight - avg) <= tolerance;

            // Auto-generate flight level from cruise altitude
            int altitude = dto.CruiseAltitude ?? 35000;
            string flLevel = dto.FlightLevel ?? $"FL{altitude / 100}";

            // Estimate fuel burn: ~4.5 kg/km for B777F
            decimal fuelLoad = dto.FuelLoad ?? totalWeight * 0.15m + 5000;
            decimal fuelBurn = dto.EstimatedFuelBurn ?? fuelLoad * 0.85m;

            var plan = new FlightPlan
            {
                FlightId = flight.Id,
                Route = $"{flight.Origin}-{flight.Destination}",
                AlternateAirport = dto.AlternateAirport?.Trim().ToUpper() ?? string.Empty,
                FuelLoad = Math.Round(fuelLoad, 2),
                EstimatedFuelBurn = Math.Round(fuelBurn, 2),
                CruiseAltitude = altitude,
                CruiseSpeed = dto.CruiseSpeed ?? 480,
                FlightLevel = flLevel,
                PlannedWeight = totalWeight,
                TotalBookings = activeBookings.Count,
                ForwardZoneWeight = fwdWeight,
                MidZoneWeight = midWeight,
                AftZoneWeight = aftWeight,
                IsBalanced = isBalanced,
                IsFinalized = false,
                Remarks = dto.Remarks ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(plan);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Flight plan created for {Flight}: {Weight} kg, {Bookings} bookings, Balanced={Balanced}",
                flight.FlightNumber, totalWeight, activeBookings.Count, isBalanced);

            return plan;
        }

        // ── FINALIZE PLAN ─────────────────────────────────────────

        public async Task<FlightPlan> FinalizePlan(int planId, string? remarks = null)
        {
            var plan = await _repo.GetByIdAsync(planId)
                ?? throw new NotFoundException("Flight Plan", planId);

            if (plan.IsFinalized)
                throw new ConflictException(
                    $"Flight Plan {planId} is already finalized.");

            if (!plan.IsBalanced)
                throw new BusinessException(
                    "Cannot finalize an unbalanced flight plan. " +
                    "Redistribute cargo across zones first.");

            plan.IsFinalized = true;
            plan.FinalizedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(remarks))
                plan.Remarks = remarks;

            // Transition flight status to Boarding
            if (plan.Flight != null &&
                plan.Flight.Status == FlightStatus.Scheduled)
                plan.Flight.Status = FlightStatus.Boarding;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Flight Plan {Id} finalized — Flight {Flight} → Boarding",
                planId, plan.Flight?.FlightNumber);

            return plan;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<FlightPlan> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Flight Plan", id);
        }

        public async Task<FlightPlan> GetByFlight(int flightId)
        {
            return await _repo.GetByFlightIdAsync(flightId)
                ?? throw new NotFoundException(
                    $"No flight plan found for Flight #{flightId}.");
        }

        public async Task<List<FlightPlan>> GetAll(bool? isFinalized = null)
        {
            return await _repo.GetAllAsync(isFinalized);
        }
    }
}
