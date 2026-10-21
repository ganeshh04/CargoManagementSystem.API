using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.States;
using Humanizer;
using Mscc.GenerativeAI.Types;
using Xunit;

namespace CargoManagementSystem.Tests.Tests.Bookings
{
    public class BookingStateTests
    {

        public static IEnumerable<object[]> AllStatuses =>
    Enum.GetValues<BookingStatus>().Select(s => new object[] { s });

        [Theory]
        [MemberData(nameof(AllStatuses))]
        public void Factory_ReturnsMatchingState_ForEveryStatus(BookingStatus status)
        {
            var state = BookingStateFactory.For(status);

            Assert.Equal(status, state.Status);
        }

        [Theory]
        [InlineData(BookingStatus.Delivered)]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Expired)]
        public void TerminalState_CannotMoveAnywhere(BookingStatus terminal)
        {
            var state = BookingStateFactory.For(terminal);

            foreach (var target in Enum.GetValues<BookingStatus>())
            {
                Assert.False(state.CanMoveTo(target), $"{terminal} should not move to {target}");
            }
        }
        // Test 3: every legal arrow from your table
        [Theory]
        [InlineData(BookingStatus.Pending, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.Pending, BookingStatus.AssignedToFlight)]
        [InlineData(BookingStatus.Pending, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Pending, BookingStatus.Expired)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.AssignedToFlight)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.InTransit)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.InTransit, BookingStatus.Delivered)]
        public void CanMoveTo_LegalTransition_ReturnsTrue(BookingStatus from, BookingStatus to)
        {
            var state = BookingStateFactory.For(from);

            Assert.True(state.CanMoveTo(to));
        }

        // Test 4: illegal moves (your turn to write the body)
        [Theory]
        [InlineData(BookingStatus.Pending, BookingStatus.InTransit)]
        [InlineData(BookingStatus.Pending, BookingStatus.Delivered)]
        [InlineData(BookingStatus.Pending, BookingStatus.Pending)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.Pending)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.InTransit)]
        [InlineData(BookingStatus.Confirmed, BookingStatus.Delivered)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Pending)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Delivered)]
        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Expired)]
        [InlineData(BookingStatus.InTransit, BookingStatus.Pending)]
        [InlineData(BookingStatus.InTransit, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.InTransit, BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Delivered, BookingStatus.Pending)]
        [InlineData(BookingStatus.Cancelled, BookingStatus.Confirmed)]
        [InlineData(BookingStatus.Expired, BookingStatus.Confirmed)]
        public void CanMoveTo_IllegalTransition_ReturnsFalse(BookingStatus from, BookingStatus to)
        {
            var state = BookingStateFactory.For(from);

            Assert.False(state.CanMoveTo(to));
        }

       
        [Theory]
        [InlineData(BookingStatus.Pending)]
        [InlineData(BookingStatus.Confirmed)]
        [InlineData(BookingStatus.AssignedToFlight)]
        public void EnsureCanCancel_CancellableStates_DoNotThrow(BookingStatus status)
        {
            var state = BookingStateFactory.For(status);

            var ex = Record.Exception(() => state.EnsureCanCancel());

            Assert.Null(ex);
        }
    }
}