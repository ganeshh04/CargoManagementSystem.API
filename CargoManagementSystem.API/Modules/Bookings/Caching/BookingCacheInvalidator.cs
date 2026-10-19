using Microsoft.Extensions.Primitives;

namespace CargoManagementSystem.API.Modules.Bookings.Caching
{
    public class BookingCacheInvalidator : IBookingCacheInvalidator
    {
        private CancellationTokenSource _cts = new();
        private readonly object _lock = new();

        public IChangeToken GetChangeToken()
        {
            lock (_lock)
            {
                return new CancellationChangeToken(_cts.Token);
            }
        }

        public void InvalidateAll()
        {
            CancellationTokenSource old;
            lock (_lock)
            {
                old = _cts;
                _cts = new CancellationTokenSource();
            }
            old.Cancel();   // evicts every entry tied to the old token
        }
    }
}