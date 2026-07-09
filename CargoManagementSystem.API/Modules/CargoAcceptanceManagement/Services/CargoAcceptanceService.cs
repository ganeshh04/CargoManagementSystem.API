using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Repository;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services
{
    public class CargoAcceptanceService
    {
        private readonly ICargoAcceptanceRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<CargoAcceptanceService> _logger;

        public CargoAcceptanceService(
            ICargoAcceptanceRepository repo,
            AppDbContext context,
            ILogger<CargoAcceptanceService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── ACCEPT ────────────────────────────────────────────────

        public async Task<CargoAcceptance> Accept(CargoAcceptanceDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (dto.ActualWeight <= 0)
                errors.Add("Actual weight must be greater than 0.");

            if (dto.ActualPieces <= 0)
                errors.Add("Actual pieces must be at least 1.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus == BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot accept cargo for a cancelled booking.");

            // Prevent duplicate acceptance
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null && existing.Status == AcceptanceStatus.Accepted)
                throw new ConflictException(
                    $"Cargo for Booking {booking.AWBNumber} is already accepted.");

            // Check all 5 checklist items
            bool allPassed =
                dto.SecurityChecked &&
                dto.CargoScreened &&
                dto.DangerousGoodsValidated &&
                dto.PackagingVerified &&
                dto.DocumentationVerified;

            // Partial acceptance — some checks passed
            int passedCount = new[]
            {
                dto.SecurityChecked,
                dto.CargoScreened,
                dto.DangerousGoodsValidated,
                dto.PackagingVerified,
                dto.DocumentationVerified
            }.Count(x => x);

            AcceptanceStatus status;
            string? rejectionReason = dto.RejectionReason;

            if (allPassed)
                status = AcceptanceStatus.Accepted;
            else if (passedCount >= 3)
            {
                status = AcceptanceStatus.PartialAcceptance;
                rejectionReason ??= BuildRejectionReason(dto);
            }
            else
            {
                status = AcceptanceStatus.Rejected;
                rejectionReason ??= BuildRejectionReason(dto);
            }

            // Check weight variance — flag if > 5%
            decimal variance = Math.Abs(dto.ActualWeight - booking.Weight);
            decimal variancePct = booking.Weight > 0
                ? variance / booking.Weight * 100 : 0;

            if (variancePct > 5 && status == AcceptanceStatus.Accepted)
            {
                _logger.LogWarning(
                    "Weight variance {Pct}% for Booking {AWB}",
                    Math.Round(variancePct, 1), booking.AWBNumber);
            }

            var acceptance = new CargoAcceptance
            {
                BookingId = dto.BookingId,
                Status = status,
                ActualWeight = dto.ActualWeight,
                ActualPieces = dto.ActualPieces,
                SecurityChecked = dto.SecurityChecked,
                CargoScreened = dto.CargoScreened,
                DangerousGoodsValidated = dto.DangerousGoodsValidated,
                PackagingVerified = dto.PackagingVerified,
                DocumentationVerified = dto.DocumentationVerified,
                Condition = dto.Condition,
                Remarks = dto.Remarks,
                RejectionReason = rejectionReason,
                AcceptedBy = dto.AcceptedBy ?? "System",
                AcceptanceLocation = dto.AcceptanceLocation ?? string.Empty,
                AcceptedAt = DateTime.UtcNow
            };

            // Update booking status on acceptance
            if (status == AcceptanceStatus.Accepted ||
                status == AcceptanceStatus.PartialAcceptance)
                booking.BookingStatus = BookingStatus.Confirmed;

            await _repo.AddAsync(acceptance);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo acceptance: Booking {AWB} → {Status} ({Score}/5 checks passed)",
                booking.AWBNumber, status, passedCount);

            return acceptance;
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        public async Task<CargoAcceptance> UpdateStatus(
            int id,
            UpdateAcceptanceStatusDto dto)
        {
            var acceptance = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Cargo Acceptance", id);

            if (acceptance.Status == AcceptanceStatus.Accepted &&
                dto.Status == AcceptanceStatus.Rejected)
                throw new BusinessException(
                    "Cannot reject already accepted cargo.");

            acceptance.Status = dto.Status;
            acceptance.Remarks = dto.Remarks ?? acceptance.Remarks;
            acceptance.RejectionReason = dto.RejectionReason ?? acceptance.RejectionReason;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Acceptance {Id} status updated to {Status}", id, dto.Status);

            return acceptance;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<CargoAcceptance> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Cargo Acceptance", id);
        }

        public async Task<CargoAcceptance> GetByBooking(int bookingId)
        {
            return await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No acceptance record for Booking #{bookingId}.");
        }

        public async Task<List<CargoAcceptance>> GetAll(
            AcceptanceStatus? status = null)
        {
            return await _repo.GetAllAsync(status);
        }

        public async Task<AcceptanceSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── HELPER ────────────────────────────────────────────────

        private static string BuildRejectionReason(CargoAcceptanceDto dto)
        {
            var failed = new List<string>();
            if (!dto.SecurityChecked) failed.Add("Security check failed");
            if (!dto.CargoScreened) failed.Add("Cargo screening failed");
            if (!dto.DangerousGoodsValidated) failed.Add("DG validation failed");
            if (!dto.PackagingVerified) failed.Add("Packaging not verified");
            if (!dto.DocumentationVerified) failed.Add("Documentation incomplete");
            return string.Join(", ", failed);
        }
    }
}
