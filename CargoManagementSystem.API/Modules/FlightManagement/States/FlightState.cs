using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.FlightManagement.Models;

namespace CargoManagementSystem.API.Modules.FlightManagement.States
{
    public abstract class FlightState
    {
        public abstract FlightStatus Status { get; }
        protected abstract FlightStatus[] Next { get; }

        // Defaults are the restrictive answer. Open states override them.
        public virtual bool AcceptsBookings => false;
        public virtual bool AllowsScheduleChange => false;

        public bool CanMoveTo(FlightStatus target) => Next.Contains(target);

        // Cancelling is allowed exactly when Cancelled is a legal next status
        public virtual void EnsureCanCancel()
        {
            if (!CanMoveTo(FlightStatus.Cancelled))
                throw new BusinessException($"Cannot cancel a {Status} flight.");
        }

        public void EnsureAcceptsBookings()
        {
            if (!AcceptsBookings)
                throw new BusinessException($"Cannot allocate to a {Status} flight.");
        }
    }

    public class ScheduledState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Scheduled;
        protected override FlightStatus[] Next => new[]
        {
            FlightStatus.Boarding, FlightStatus.Delayed, FlightStatus.Cancelled
        };
        public override bool AcceptsBookings => true;
        public override bool AllowsScheduleChange => true;
    }

    public class DelayedState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Delayed;
        protected override FlightStatus[] Next => new[]
        {
            FlightStatus.Scheduled, FlightStatus.Boarding, FlightStatus.Cancelled
        };
        public override bool AcceptsBookings => true;
        public override bool AllowsScheduleChange => true;
    }

    public class BoardingState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Boarding;
        protected override FlightStatus[] Next => new[]
        {
            FlightStatus.Departed, FlightStatus.Delayed, FlightStatus.Cancelled
        };
        // Cargo cut-off: no new bookings, no schedule change
    }

    public class DepartedState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Departed;
        protected override FlightStatus[] Next => new[] { FlightStatus.InFlight };
    }

    public class InFlightState : FlightState
    {
        public override FlightStatus Status => FlightStatus.InFlight;
        protected override FlightStatus[] Next => new[] { FlightStatus.Arrived };

        public override void EnsureCanCancel()
            => throw new BusinessException("Cannot cancel a flight that is in the air.");
    }

    public class ArrivedState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Arrived;
        protected override FlightStatus[] Next => Array.Empty<FlightStatus>();

        public override void EnsureCanCancel()
            => throw new BusinessException("Cannot cancel an arrived flight.");
    }

    public class CancelledState : FlightState
    {
        public override FlightStatus Status => FlightStatus.Cancelled;
        protected override FlightStatus[] Next => Array.Empty<FlightStatus>();

        // ConflictException on purpose: the API keeps returning 409 here
        public override void EnsureCanCancel()
            => throw new ConflictException("Flight is already cancelled.");
    }

    public static class FlightStateFactory
    {
        public static FlightState For(FlightStatus status) => status switch
        {
            FlightStatus.Scheduled => new ScheduledState(),
            FlightStatus.Delayed => new DelayedState(),
            FlightStatus.Boarding => new BoardingState(),
            FlightStatus.Departed => new DepartedState(),
            FlightStatus.InFlight => new InFlightState(),
            FlightStatus.Arrived => new ArrivedState(),
            FlightStatus.Cancelled => new CancelledState(),
            _ => throw new InvalidOperationException($"No state defined for {status}.")
        };
    }
}