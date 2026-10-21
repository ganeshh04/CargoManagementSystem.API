using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.Bookings.Models;
using System.Threading.Channels;

namespace CargoManagementSystem.API.Modules.Bookings.States
{
    public abstract class BookingState
    {
        public abstract BookingStatus Status { get; }
        protected abstract BookingStatus[] Next { get; }

        public bool CanMoveTo(BookingStatus target) => Next.Contains(target);

        public virtual void EnsureCanMoveTo(BookingStatus target)
        {
            if (!CanMoveTo(target))
                throw new BusinessException(
                    $"A booking cannot move from {Status} to {target}.");
        }

        public virtual void EnsureCanCancel() => EnsureCanMoveTo(BookingStatus.Cancelled);
    }

    public class PendingState : BookingState
    {
        public override BookingStatus Status => BookingStatus.Pending;
        protected override BookingStatus[] Next => new[]
        {
            BookingStatus.Confirmed, BookingStatus.AssignedToFlight,
            BookingStatus.Cancelled, BookingStatus.Expired
        };
    }

    public class DeliveredState : BookingState
    {
        public override BookingStatus Status => BookingStatus.Delivered;
        protected override BookingStatus[] Next => Array.Empty<BookingStatus>();

        public override void EnsureCanCancel()
            => throw new BusinessException("Cannot cancel a delivered booking.");
    }
    public class ConfirmedState : BookingState
    {
        public override BookingStatus Status => BookingStatus.Confirmed;
        protected override BookingStatus[] Next => new[]
        {
            BookingStatus.AssignedToFlight,
            BookingStatus.Cancelled
        };
    }

    public class AssignedToFlightState : BookingState
    {
        public override BookingStatus Status => BookingStatus.AssignedToFlight;

        protected override BookingStatus[] Next => new[]
        {
            BookingStatus.Confirmed,
            BookingStatus.InTransit,
            BookingStatus.Cancelled
        };

    }

    public class InTransitState : BookingState
    {
        public override BookingStatus Status => BookingStatus.InTransit;
        protected override BookingStatus[] Next => new[]
      {
            BookingStatus.Delivered
           
      };

        public override void EnsureCanCancel()
            => throw new BusinessException("Cannot cancel a booking that is already in transit.");

    }

    public class CancelledState : BookingState
    {
        public override BookingStatus Status => BookingStatus.Cancelled;

        protected override BookingStatus[] Next => Array.Empty<BookingStatus>();

        public override void EnsureCanCancel()
            => throw new ConflictException("Booking is already cancelled.");

    }

    public class ExpiredState : BookingState
    {
        public override BookingStatus Status => BookingStatus.Expired;

        protected override BookingStatus[] Next => Array.Empty<BookingStatus>();

        public override void EnsureCanCancel()
            => throw new BusinessException("Cannot cancel an expired booking.");

    }
}