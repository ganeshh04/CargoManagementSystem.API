using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Models;
using CargoManagementSystem.API.Modules.Warehouse.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Warehouse.Services
{
    public class WarehouseService
    {
        private readonly IWarehouseRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<WarehouseService> _logger;

        public WarehouseService(
            IWarehouseRepository repo,
            AppDbContext context,
            ILogger<WarehouseService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CHECK IN ──────────────────────────────────────────────

        public async Task<WarehouseCargo> CheckIn(CargoCheckInDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.StorageLocation))
                errors.Add("Storage location is required.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking exists
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus == Bookings.Models.BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot check in cargo for a cancelled booking.");

            // Prevent duplicate check-in
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null &&
                existing.Status != WarehouseStatus.CheckedOut)
                throw new ConflictException(
                    $"Cargo for Booking {booking.AWBNumber} is already " +
                    $"checked in (Status: {existing.Status}).");

            var cargo = new WarehouseCargo
            {
                BookingId = dto.BookingId,
                StorageLocation = dto.StorageLocation.Trim().ToUpper(),
                Status = WarehouseStatus.CheckedIn,
                Weight = dto.ActualWeight ?? booking.Weight,
                Pieces = dto.ActualPieces ?? booking.Pieces,
                CheckedInBy = dto.CheckedInBy?.Trim() ?? "System",
                IsScanned = false,
                IsDamaged = false,
                CheckInTime = DateTime.UtcNow
            };

            await _repo.AddAsync(cargo);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo checked in: Booking {AWB} → Location {Location} by {Staff}",
                booking.AWBNumber, cargo.StorageLocation, cargo.CheckedInBy);

            return cargo;
        }

        // ── SCAN ──────────────────────────────────────────────────

        public async Task<string> Scan(int bookingId)
        {
            var cargo = await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo found for Booking #{bookingId}.");

            if (cargo.IsScanned)
                throw new ConflictException(
                    $"Cargo for Booking #{bookingId} is already scanned.");

            if (cargo.IsDamaged)
                throw new BusinessException(
                    "Cannot scan damaged cargo. Resolve damage report first.");

            cargo.IsScanned = true;
            cargo.ScannedAt = DateTime.UtcNow;
            cargo.Status = WarehouseStatus.Scanned;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo scanned: Booking #{BookingId} at {Location}",
                bookingId, cargo.StorageLocation);

            return $"Cargo at {cargo.StorageLocation} scanned successfully.";
        }

        // ── REPORT DAMAGE ─────────────────────────────────────────

        public async Task<string> ReportDamage(DamageReportDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Remarks))
                throw new ValidationException("Damage remarks are required.");

            var cargo = await _repo.GetByBookingIdAsync(dto.BookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo found for Booking #{dto.BookingId}.");

            if (cargo.IsDamaged)
                throw new ConflictException(
                    "Damage has already been reported for this cargo.");

            cargo.IsDamaged = true;
            cargo.DamageRemarks = dto.Remarks.Trim();
            cargo.DamageDescription = dto.Description?.Trim();
            cargo.Status = WarehouseStatus.Damaged;

            await _repo.SaveChangesAsync();

            _logger.LogWarning(
                "Cargo damage reported: Booking #{BookingId} — {Remarks}",
                dto.BookingId, dto.Remarks);

            return $"Damage reported for cargo at {cargo.StorageLocation}.";
        }

        // ── RELEASE ───────────────────────────────────────────────

        public async Task<string> Release(int bookingId)
        {
            var cargo = await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo found for Booking #{bookingId}.");

            if (cargo.Status == WarehouseStatus.Released)
                throw new ConflictException("Cargo is already released.");

            if (cargo.IsDamaged)
                throw new BusinessException(
                    "Cannot release damaged cargo. Resolve damage report first.");

            if (!cargo.IsScanned)
                throw new BusinessException(
                    "Cargo must be scanned before release. Scan it first.");

            cargo.Status = WarehouseStatus.Released;
            cargo.ReleaseTime = DateTime.UtcNow;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo released: Booking #{BookingId} from {Location}",
                bookingId, cargo.StorageLocation);

            return $"Cargo released for loading from {cargo.StorageLocation}.";
        }

        // ── MARK READY FOR LOADING ────────────────────────────────

        public async Task<string> MarkReadyForLoading(int bookingId)
        {
            var cargo = await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo for Booking #{bookingId}.");

            if (cargo.IsDamaged)
                throw new BusinessException("Damaged cargo cannot be marked ready.");

            cargo.Status = WarehouseStatus.ReadyForLoading;
            await _repo.SaveChangesAsync();

            return $"Cargo at {cargo.StorageLocation} marked as ready for loading.";
        }

        // ── UPDATE LOCATION ───────────────────────────────────────

        public async Task<WarehouseCargo> UpdateLocation(
            int bookingId,
            UpdateStorageLocationDto dto)
        {
            var cargo = await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo for Booking #{bookingId}.");

            var oldLocation = cargo.StorageLocation;
            cargo.StorageLocation = dto.StorageLocation.Trim().ToUpper();

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo moved: Booking #{BookingId} from {Old} to {New}",
                bookingId, oldLocation, cargo.StorageLocation);

            return cargo;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<WarehouseCargo> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Warehouse Cargo", id);
        }

        public async Task<WarehouseCargo> GetByBooking(int bookingId)
        {
            return await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No warehouse cargo for Booking #{bookingId}.");
        }

        public async Task<List<WarehouseCargo>> GetAll(WarehouseStatus? status = null)
        {
            return await _repo.GetAllAsync(status);
        }

        public async Task<WarehouseSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }
    }
}
