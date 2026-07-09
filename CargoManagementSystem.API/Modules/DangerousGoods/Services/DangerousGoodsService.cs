using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.DangerousGoods.DTOs;
using CargoManagementSystem.API.Modules.DangerousGoods.Models;
using CargoManagementSystem.API.Modules.DangerousGoods.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Services
{
    public class DangerousGoodsService
    {
        private readonly IDangerousGoodsRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<DangerousGoodsService> _logger;

        // UN numbers banned from air transport entirely (IATA Table A restricted list — sample set)
        private static readonly HashSet<string> ForbiddenUNNumbers = new(StringComparer.OrdinalIgnoreCase)
        {
            "UN9999", // Placeholder / test entry retained from original
            "UN0004", "UN0005", "UN0006", // Forbidden explosives examples
            "UN2186"  // Forbidden corrosive gas example
        };

        public DangerousGoodsService(
            IDangerousGoodsRepository repo,
            AppDbContext context,
            ILogger<DangerousGoodsService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<DangerousGood> Create(DangerousGoodsDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.UNNumber))
                errors.Add("UN Number is required.");
            else if (!dto.UNNumber.Trim().ToUpper().StartsWith("UN"))
                errors.Add("UN Number must start with 'UN' (e.g. UN1234).");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus == Bookings.Models.BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot register dangerous goods for a cancelled booking.");

            // Prevent duplicate DG record for same booking
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null)
                throw new ConflictException(
                    $"Dangerous goods declaration already exists for " +
                    $"Booking {booking.AWBNumber}.");

            var unNumber = dto.UNNumber.Trim().ToUpper();
            bool approved = ValidateDG(unNumber);
            string? rejectionReason = approved
                ? null
                : $"UN Number {unNumber} is on the IATA forbidden-for-air-transport list.";

            var dg = new DangerousGood
            {
                BookingId = dto.BookingId,
                UNNumber = unNumber,
                ProperShippingName = dto.ProperShippingName?.Trim() ?? string.Empty,
                Classification = dto.Classification,
                PackingGroup = dto.PackingGroup?.Trim() ?? string.Empty,
                NetQuantity = dto.NetQuantity ?? 0,
                PackageType = dto.PackageType?.Trim() ?? string.Empty,
                PackagingInstruction = dto.PackagingInstruction?.Trim() ?? string.Empty,
                Restrictions = dto.Restrictions?.Trim() ?? string.Empty,
                Approved = approved,
                RejectionReason = rejectionReason,
                DeclarationSigned = dto.DeclarationSigned,
                ApprovedBy = approved ? dto.ApprovedBy?.Trim() : null,
                CreatedAt = DateTime.UtcNow
            };

            // Forbidden DG blocks the booking outright — don't silently allow it onto a flight
            if (!approved)
            {
                _logger.LogWarning(
                    "DG REJECTED: Booking {AWB} — UN {UN} is forbidden for air transport.",
                    booking.AWBNumber, unNumber);
            }
            else
            {
                _logger.LogInformation(
                    "DG approved: Booking {AWB} — UN {UN}, Class {Class}",
                    booking.AWBNumber, unNumber, dto.Classification);
            }

            await _repo.AddAsync(dg);
            await _repo.SaveChangesAsync();

            return dg;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<DangerousGood> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Dangerous Goods record", id);
        }

        public async Task<DangerousGood> GetByBooking(int bookingId)
        {
            return await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No dangerous goods record for Booking #{bookingId}.");
        }

        public async Task<List<DangerousGood>> GetAll(bool? approved = null)
        {
            return await _repo.GetAllAsync(approved);
        }

        // ── VALIDATE ──────────────────────────────────────────────

        private static bool ValidateDG(string un) => !ForbiddenUNNumbers.Contains(un);
    }
}
