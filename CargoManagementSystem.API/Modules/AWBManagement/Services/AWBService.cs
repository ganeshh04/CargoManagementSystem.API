using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AWBManagement.DTOs;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using CargoManagementSystem.API.Modules.AWBManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AWBManagement.Services
{
    public class AWBService
    {
        private readonly IAWBRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<AWBService> _logger;

        public AWBService(
            IAWBRepository repo,
            AppDbContext context,
            ILogger<AWBService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<AWB> Create(CreateAWBDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.ShipperName))
                errors.Add("Shipper name is required.");

            if (string.IsNullOrWhiteSpace(dto.ConsigneeName))
                errors.Add("Consignee name is required.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking
            var booking = await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Pricing)
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus == Bookings.Models.BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot issue AWB for a cancelled booking.");

            // Check duplicate AWB for same booking
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null)
                throw new ConflictException(
                    $"AWB {existing.AWBNumber} already exists for " +
                    $"Booking {booking.AWBNumber}.");

            // Pull charges from pricing if available
            decimal weightCharge = booking.Pricing?.WeightCharge ?? booking.Weight * 15;
            decimal fuelSurcharge = booking.Pricing?.FuelSurcharge ?? weightCharge * 0.1667m;
            decimal security = booking.Pricing?.SecurityCharge ?? weightCharge * 0.05m;
            decimal tax = booking.Pricing?.Tax ?? (weightCharge + fuelSurcharge + security) * 0.06m;
            decimal total = weightCharge + fuelSurcharge + security + tax;

            var awb = new AWB
            {
                BookingId = dto.BookingId,
                AWBNumber = booking.AWBNumber, // Use booking's AWB number
                ShipperName = dto.ShipperName.Trim(),
                ShipperAddress = dto.ShipperAddress?.Trim() ?? string.Empty,
                ShipperPhone = dto.ShipperPhone?.Trim() ?? string.Empty,
                ConsigneeName = dto.ConsigneeName.Trim(),
                ConsigneeAddress = dto.ConsigneeAddress?.Trim() ?? string.Empty,
                ConsigneePhone = dto.ConsigneePhone?.Trim() ?? string.Empty,
                Origin = booking.Origin,
                Destination = booking.Destination,
                Weight = booking.Weight,
                Pieces = booking.Pieces,
                CargoDescription = booking.Description,
                FlightNumber = booking.Flight?.FlightNumber,
                WeightCharge = Math.Round(weightCharge, 2),
                FuelSurcharge = Math.Round(fuelSurcharge, 2),
                SecurityCharge = Math.Round(security, 2),
                Tax = Math.Round(tax, 2),
                TotalCharges = Math.Round(total, 2),
                Currency = "USD",
                Status = AWBStatus.Issued,
                IssueDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                LastUpdatedTime = DateTime.UtcNow
            };

            await _repo.AddAsync(awb);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "AWB {Number} issued for Booking {BookingId}",
                awb.AWBNumber, dto.BookingId);

            return awb;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<AWB> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("AWB", id);
        }

        public async Task<AWB> GetByNumber(string awbNumber)
        {
            return await _repo.GetByAWBNumberAsync(awbNumber)
                ?? throw new NotFoundException(
                    $"AWB '{awbNumber.ToUpper()}' not found.");
        }

        public async Task<List<AWB>> GetAll(AWBStatus? status = null)
        {
            return await _repo.GetAllAsync(status);
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        public async Task<AWB> UpdateStatus(UpdateAWBStatusDto dto)
        {
            var awb = await _repo.GetByIdAsync(dto.AWBId)
                ?? throw new NotFoundException("AWB", dto.AWBId);

            if (awb.Status == AWBStatus.Cancelled)
                throw new BusinessException("Cannot update a cancelled AWB.");

            if (awb.Status == AWBStatus.Delivered && dto.Status != AWBStatus.Delivered)
                throw new BusinessException("Cannot revert a delivered AWB.");

            awb.Status = dto.Status;
            awb.LastUpdatedTime = DateTime.UtcNow;

            // Sync booking status when AWB delivered
            if (dto.Status == AWBStatus.Delivered && awb.Booking != null)
                awb.Booking.BookingStatus = Bookings.Models.BookingStatus.Delivered;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "AWB {Number} status updated to {Status}",
                awb.AWBNumber, dto.Status);

            return awb;
        }
    }
}
