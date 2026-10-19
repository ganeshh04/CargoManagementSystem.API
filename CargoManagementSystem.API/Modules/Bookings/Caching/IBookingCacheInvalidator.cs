using Microsoft.Extensions.Primitives;

namespace CargoManagementSystem.API.Modules.Bookings.Caching
{
    public interface IBookingCacheInvalidator
    {
        IChangeToken GetChangeToken();
        void InvalidateAll();
    }
}