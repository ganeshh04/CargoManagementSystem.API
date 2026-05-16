using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Warehouse.Services
{
    public class WarehouseService
    {
        private readonly AppDbContext _context;

        public WarehouseService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        CheckIn(CargoCheckInDto request)
        {
            var booking =
                await _context.Bookings
                .FirstOrDefaultAsync(
                    x => x.Id ==
                    request.BookingId);

            if (booking == null)
                return "Booking not found";

            var cargo =
                new WarehouseCargo
                {
                  

                    BookingId =
                    request.BookingId,

                    StorageLocation =
                    request.StorageLocation,

                    Status =
                    WarehouseStatus.CheckedIn
                };

            _context.WarehouseCargos
                .Add(cargo);

            await _context.SaveChangesAsync();

            return "Cargo Checked-In";
        }

        public async Task<string>
        Scan(int bookingId)
        {
            var cargo =
            await _context
            .WarehouseCargos
            .FirstOrDefaultAsync(
            x => x.BookingId ==
            bookingId);

            if (cargo == null)
                return "Not found";

            cargo.IsScanned = true;

            cargo.Status =
            WarehouseStatus.Scanned;

            await _context
            .SaveChangesAsync();

            return "Cargo scanned";
        }

        public async Task<string>
        ReportDamage(
            DamageReportDto request)
        {
            var cargo =
            await _context
            .WarehouseCargos
            .FirstOrDefaultAsync(
            x => x.BookingId ==
            request.BookingId);

            if (cargo == null)
                return "Not found";

            cargo.IsDamaged = true;

            cargo.DamageRemarks =
            request.Remarks;

            cargo.Status =
            WarehouseStatus.Damaged;

            await _context
            .SaveChangesAsync();

            return
            "Damage reported";
        }

        public async Task<string>
        Release(int bookingId)
        {
            var cargo =
            await _context
            .WarehouseCargos
            .FirstOrDefaultAsync(
            x => x.BookingId ==
            bookingId);

            if (cargo == null)
                return "Not found";

            cargo.Status =
            WarehouseStatus.Released;

            await _context
            .SaveChangesAsync();

            return
            "Released for flight";
        }
    }
}