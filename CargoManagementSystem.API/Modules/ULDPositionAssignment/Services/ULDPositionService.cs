using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules
.ULDPositionAssignment.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Services
{
    public class ULDPositionService
    {
        private readonly
        AppDbContext _context;

        public ULDPositionService(
        AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        Assign(
        AssignULDPositionDto request)
        {
            var uld =
            await _context.ULDs
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.ULDId);

            var position =
            await _context
            .ULDPositions
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.PositionId);

            if (uld == null ||
               position == null)
            {
                return
                "Not found";
            }

            if (position
            .IsOccupied)
            {
                return
                "Position occupied";
            }

            if (
            uld.CurrentWeight
            >
            position.MaxWeight)
            {
                return
                "Position overload";
            }

            position.IsOccupied =
                true;

            position.ULDId =
                uld.Id;

            await _context
            .SaveChangesAsync();

            return
            "ULD assigned";
        }
    }
}