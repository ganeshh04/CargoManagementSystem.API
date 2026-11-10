//using CargoManagementSystem.API.Modules.Bookings.Models;
//using CargoManagementSystem.API.Modules.Bookings.States;
//using Humanizer;
//using Mscc.GenerativeAI.Types;
//using Xunit;

//namespace CargoManagementSystem.Tests.Tests.Bookings
//{
//    public class BookingStateTests
//    {

//        public static IEnumerable<object[]> AllStatuses =>
//    Enum.GetValues<BookingStatus>().Select(s => new object[] { s });

//        [Theory]
//        [MemberData(nameof(AllStatuses))]
//        public void Factory_ReturnsMatchingState_ForEveryStatus(BookingStatus status)
//        {
//            var state = BookingStateFactory.For(status);

//            Assert.Equal(status, state.Status);
//        }

//        [Theory]
//        [InlineData(BookingStatus.Delivered)]
//        [InlineData(BookingStatus.Cancelled)]
//        [InlineData(BookingStatus.Expired)]
//        public void TerminalState_CannotMoveAnywhere(BookingStatus terminal)
//        {
//            var state = BookingStateFactory.For(terminal);

//            foreach (var target in Enum.GetValues<BookingStatus>())
//            {
//                Assert.False(state.CanMoveTo(target), $"{terminal} should not move to {target}");
//            }
//        }
//        // Test 3: every legal arrow from your table
//        [Theory]
//        [InlineData(BookingStatus.Pending, BookingStatus.Confirmed)]
//        [InlineData(BookingStatus.Pending, BookingStatus.AssignedToFlight)]
//        [InlineData(BookingStatus.Pending, BookingStatus.Cancelled)]
//        [InlineData(BookingStatus.Pending, BookingStatus.Expired)]
//        [InlineData(BookingStatus.Confirmed, BookingStatus.AssignedToFlight)]
//        [InlineData(BookingStatus.Confirmed, BookingStatus.Cancelled)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Confirmed)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.InTransit)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Cancelled)]
//        [InlineData(BookingStatus.InTransit, BookingStatus.Delivered)]
//        public void CanMoveTo_LegalTransition_ReturnsTrue(BookingStatus from, BookingStatus to)
//        {
//            var state = BookingStateFactory.For(from);

//            Assert.True(state.CanMoveTo(to));
//        }

//        // Test 4: illegal moves (your turn to write the body)
//        [Theory]
//        [InlineData(BookingStatus.Pending, BookingStatus.InTransit)]
//        [InlineData(BookingStatus.Pending, BookingStatus.Delivered)]
//        [InlineData(BookingStatus.Pending, BookingStatus.Pending)]
//        [InlineData(BookingStatus.Confirmed, BookingStatus.Pending)]
//        [InlineData(BookingStatus.Confirmed, BookingStatus.InTransit)]
//        [InlineData(BookingStatus.Confirmed, BookingStatus.Delivered)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Pending)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Delivered)]
//        [InlineData(BookingStatus.AssignedToFlight, BookingStatus.Expired)]
//        [InlineData(BookingStatus.InTransit, BookingStatus.Pending)]
//        [InlineData(BookingStatus.InTransit, BookingStatus.Confirmed)]
//        [InlineData(BookingStatus.InTransit, BookingStatus.Cancelled)]
//        [InlineData(BookingStatus.Delivered, BookingStatus.Pending)]
//        [InlineData(BookingStatus.Cancelled, BookingStatus.Confirmed)]
//        [InlineData(BookingStatus.Expired, BookingStatus.Confirmed)]
//        public void CanMoveTo_IllegalTransition_ReturnsFalse(BookingStatus from, BookingStatus to)
//        {
//            var state = BookingStateFactory.For(from);

//            Assert.False(state.CanMoveTo(to));
//        }


//        [Theory]
//        [InlineData(BookingStatus.Pending)]
//        [InlineData(BookingStatus.Confirmed)]
//        [InlineData(BookingStatus.AssignedToFlight)]
//        public void EnsureCanCancel_CancellableStates_DoNotThrow(BookingStatus status)
//        {
//            var state = BookingStateFactory.For(status);

//            var ex = Record.Exception(() => state.EnsureCanCancel());

//            Assert.Null(ex);
//        }
//    }
//}



using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.States;
using Xunit;

namespace CargoManagementSystem.Tests.Tests.Bookings
{
    public class BookingStateTests
    {
        // The table written once, as data. If the state classes change, this must change too.
        private static readonly HashSet<(BookingStatus Source, BookingStatus Target)> LegalMoves = new()
        {
            (BookingStatus.Pending, BookingStatus.Confirmed),
            (BookingStatus.Pending, BookingStatus.AssignedToFlight),
            (BookingStatus.Pending, BookingStatus.Cancelled),
            (BookingStatus.Pending, BookingStatus.Expired),
            (BookingStatus.Confirmed, BookingStatus.AssignedToFlight),
            (BookingStatus.Confirmed, BookingStatus.Cancelled),
            (BookingStatus.AssignedToFlight, BookingStatus.Confirmed),
            (BookingStatus.AssignedToFlight, BookingStatus.InTransit),
            (BookingStatus.AssignedToFlight, BookingStatus.Cancelled),
            (BookingStatus.InTransit, BookingStatus.Delivered),
        };

        public static IEnumerable<object[]> AllStatuses =>
            Enum.GetValues<BookingStatus>().Select(s => new object[] { s });

        public static IEnumerable<object[]> AllPairs =>
            from source in Enum.GetValues<BookingStatus>()
            from target in Enum.GetValues<BookingStatus>()
            select new object[] { source, target };

        // Catches a new enum value added without a state class (the original 3-state bug)
        [Theory]
        [MemberData(nameof(AllStatuses))]
        public void Factory_ReturnsMatchingState_ForEveryStatus(BookingStatus status)
        {
            var state = BookingStateFactory.For(status);

            Assert.Equal(status, state.Status);
        }

        // Every source/target pair checked against the table: legal AND illegal
        [Theory]
        [MemberData(nameof(AllPairs))]
        public void CanMoveTo_MatchesTable_ForEveryPair(BookingStatus source, BookingStatus target)
        {
            var expected = LegalMoves.Contains((source, target));

            Assert.Equal(expected, BookingStateFactory.For(source).CanMoveTo(target));
        }

        [Theory]
        [InlineData(BookingStatus.Delivered)]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Expired)]
        public void TerminalState_CannotMoveAnywhere(BookingStatus terminal)
        {
            var state = BookingStateFactory.For(terminal);

            foreach (var target in Enum.GetValues<BookingStatus>())
                Assert.False(state.CanMoveTo(target), $"{terminal} should not move to {target}");
        }

        // ── EnsureCanMoveTo ───────────────────────────────────────

        [Fact]
        public void EnsureCanMoveTo_LegalMove_DoesNotThrow()
        {
            var ex = Record.Exception(() =>
                BookingStateFactory.For(BookingStatus.Pending).EnsureCanMoveTo(BookingStatus.Confirmed));

            Assert.Null(ex);
        }

        [Fact]
        public void EnsureCanMoveTo_IllegalMove_ThrowsBusinessException()
        {
            var ex = Assert.Throws<BusinessException>(() =>
                BookingStateFactory.For(BookingStatus.Delivered).EnsureCanMoveTo(BookingStatus.Pending));

            Assert.Equal("A booking cannot move from Delivered to Pending.", ex.Message);
        }

        // ── EnsureCanCancel ───────────────────────────────────────

        [Theory]
        [InlineData(BookingStatus.Pending)]
        [InlineData(BookingStatus.Confirmed)]
        [InlineData(BookingStatus.AssignedToFlight)]
        public void EnsureCanCancel_CancellableStates_DoNotThrow(BookingStatus status)
        {
            var ex = Record.Exception(() => BookingStateFactory.For(status).EnsureCanCancel());

            Assert.Null(ex);
        }

        [Theory]
        [InlineData(BookingStatus.Delivered, "Cannot cancel a delivered booking.")]
        [InlineData(BookingStatus.InTransit, "Cannot cancel a booking that is already in transit.")]
        [InlineData(BookingStatus.Expired, "Cannot cancel an expired booking.")]
        public void EnsureCanCancel_BlockedStates_ThrowBusinessException(BookingStatus status, string message)
        {
            var ex = Assert.Throws<BusinessException>(() =>
                BookingStateFactory.For(status).EnsureCanCancel());

            Assert.Equal(message, ex.Message);
        }

        [Fact]
        public void EnsureCanCancel_AlreadyCancelled_ThrowsConflictException()
        {
            var ex = Assert.Throws<ConflictException>(() =>
                BookingStateFactory.For(BookingStatus.Cancelled).EnsureCanCancel());

            Assert.Equal("Booking is already cancelled.", ex.Message);
        }
    }
}