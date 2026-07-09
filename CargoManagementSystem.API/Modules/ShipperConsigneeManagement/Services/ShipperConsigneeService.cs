using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.DTOs;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Services
{
    public class ShipperConsigneeService
    {
        private readonly IShipperConsigneeRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<ShipperConsigneeService> _logger;

        public ShipperConsigneeService(
            IShipperConsigneeRepository repo,
            AppDbContext context,
            ILogger<ShipperConsigneeService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<ShipperConsignee> Create(CreateShipperConsigneeDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.ShipperName))
                errors.Add("Shipper name is required.");

            if (string.IsNullOrWhiteSpace(dto.ConsigneeName))
                errors.Add("Consignee name is required.");

            if (dto.ShipperName?.ToUpper() == dto.ConsigneeName?.ToUpper())
                errors.Add("Shipper and consignee cannot be the same.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking exists
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            // Prevent duplicate for same booking
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null)
                throw new ConflictException(
                    $"Shipper/Consignee details already exist for " +
                    $"Booking {booking.AWBNumber}. Use update instead.");

            var data = new ShipperConsignee
            {
                BookingId = dto.BookingId,
                ShipperName = dto.ShipperName!.Trim(),
                ShipperAddress = dto.ShipperAddress?.Trim() ?? string.Empty,
                ShipperPhone = dto.ShipperPhone?.Trim() ?? string.Empty,
                ShipperEmail = dto.ShipperEmail?.Trim().ToLower() ?? string.Empty,
                ShipperAgentCode = dto.ShipperAgentCode?.Trim().ToUpper() ?? string.Empty,
                ConsigneeName = dto.ConsigneeName!.Trim(),
                ConsigneeAddress = dto.ConsigneeAddress?.Trim() ?? string.Empty,
                ConsigneePhone = dto.ConsigneePhone?.Trim() ?? string.Empty,
                ConsigneeEmail = dto.ConsigneeEmail?.Trim().ToLower() ?? string.Empty,
                NotifyParty = dto.NotifyParty?.Trim() ?? string.Empty,
                NotifyPartyAddress = dto.NotifyPartyAddress?.Trim() ?? string.Empty,
                NotifyPartyPhone = dto.NotifyPartyPhone?.Trim() ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(data);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Shipper/Consignee created for Booking {AWB}: {Shipper} → {Consignee}",
                booking.AWBNumber, data.ShipperName, data.ConsigneeName);

            return data;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<ShipperConsignee> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Shipper/Consignee record", id);
        }

        public async Task<ShipperConsignee> GetByBooking(int bookingId)
        {
            return await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No Shipper/Consignee record found for Booking #{bookingId}.");
        }

        public async Task<List<ShipperConsignee>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        // ── UPDATE ────────────────────────────────────────────────

        public async Task<ShipperConsignee> Update(int id, UpdateShipperConsigneeDto dto)
        {
            var record = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Shipper/Consignee record", id);

            // Apply only provided fields
            if (!string.IsNullOrWhiteSpace(dto.ShipperName))
                record.ShipperName = dto.ShipperName.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ShipperAddress))
                record.ShipperAddress = dto.ShipperAddress.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ShipperPhone))
                record.ShipperPhone = dto.ShipperPhone.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ShipperEmail))
                record.ShipperEmail = dto.ShipperEmail.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(dto.ConsigneeName))
                record.ConsigneeName = dto.ConsigneeName.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ConsigneeAddress))
                record.ConsigneeAddress = dto.ConsigneeAddress.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ConsigneePhone))
                record.ConsigneePhone = dto.ConsigneePhone.Trim();

            if (!string.IsNullOrWhiteSpace(dto.ConsigneeEmail))
                record.ConsigneeEmail = dto.ConsigneeEmail.Trim().ToLower();

            if (dto.NotifyParty != null)
                record.NotifyParty = dto.NotifyParty.Trim();

            if (dto.NotifyPartyAddress != null)
                record.NotifyPartyAddress = dto.NotifyPartyAddress.Trim();

            if (dto.NotifyPartyPhone != null)
                record.NotifyPartyPhone = dto.NotifyPartyPhone.Trim();

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Shipper/Consignee record {Id} updated", id);

            return record;
        }

        // ── DELETE ────────────────────────────────────────────────

        public async Task<string> Delete(int id)
        {
            var record = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Shipper/Consignee record", id);

            _context.ShipperConsignees.Remove(record);
            await _repo.SaveChangesAsync();

            return $"Shipper/Consignee record for Booking " +
                   $"{record.Booking?.AWBNumber} deleted.";
        }
    }
}
