using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Repository;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CargoManagementSystem.Tests.Tests.Flights
{
    public class FlightServiceCancelTests
    {
        private static FlightService CreateService(Mock<IFlightRepository> repo)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var context = new AppDbContext(options);

            var logger = new Mock<ILogger<FlightService>>();

            return new FlightService(repo.Object, context, logger.Object);
        }

        private static Booking NewBooking(int id, BookingStatus status, decimal weight = 100) => new()
        {
            Id = id,
            AWBNumber = $"232-0000000{id}",
            CustomerName = "Test",
            Origin = "NAG",
            Destination = "PUN",
            Weight = weight,
            BookingStatus = status
        };

        private static (Flight flight, Mock<IFlightRepository> repo) FlightWithBookings(
            FlightStatus status, decimal free, params Booking[] bookings)
        {
            var flight = new Flight
            {
                Id = 1,
                FlightNumber = "TEST1",
                Status = status,
                RemainingCapacity = free,
                Bookings = bookings.ToList()
            };

            var repo = new Mock<IFlightRepository>();
            repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(flight);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            return (flight, repo);
        }

        [Fact]
        public async Task Cancel_CancelsOnlyEligibleBookings_AndAddsBackOnlyTheirWeight()
        {
            // Arrange: 300 free; Pending, Delivered and Expired, 100 kg each
            var pending = NewBooking(1, BookingStatus.Pending);
            var delivered = NewBooking(2, BookingStatus.Delivered);
            var expired = NewBooking(3, BookingStatus.Expired);
            var (flight, repo) = FlightWithBookings(FlightStatus.Scheduled, 300, pending, delivered, expired);
            var service = CreateService(repo);

            // Act
            await service.Cancel(1);

            // Assert
            Assert.Equal(FlightStatus.Cancelled, flight.Status);
            Assert.Equal(BookingStatus.Cancelled, pending.BookingStatus);
            Assert.Equal(BookingStatus.Delivered, delivered.BookingStatus);
            Assert.Equal(BookingStatus.Expired, expired.BookingStatus);
            Assert.Equal(400, flight.RemainingCapacity);   // 300 + 100, not reset to the aircraft total
        }

        [Fact]
        public async Task Cancel_SecondTime_ThrowsConflict()
        {
            var (_, repo) = FlightWithBookings(FlightStatus.Scheduled, 300, NewBooking(1, BookingStatus.Pending));
            var service = CreateService(repo);

            await service.Cancel(1);

            await Assert.ThrowsAsync<ConflictException>(() => service.Cancel(1));
        }

        [Theory]
        [InlineData(FlightStatus.Departed)]
        [InlineData(FlightStatus.InFlight)]
        [InlineData(FlightStatus.Arrived)]
        public async Task Cancel_BlockedFlightStatus_ThrowsAndChangesNothing(FlightStatus status)
        {
            var pending = NewBooking(1, BookingStatus.Pending);
            var (flight, repo) = FlightWithBookings(status, 300, pending);
            var service = CreateService(repo);

            await Assert.ThrowsAsync<BusinessException>(() => service.Cancel(1));

            Assert.Equal(status, flight.Status);
            Assert.Equal(BookingStatus.Pending, pending.BookingStatus);
            Assert.Equal(300, flight.RemainingCapacity);
        }

        [Fact]
        public async Task Cancel_UnknownFlight_ThrowsNotFound()
        {
            var repo = new Mock<IFlightRepository>();
            repo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Flight?)null);
            var service = CreateService(repo);

            await Assert.ThrowsAsync<NotFoundException>(() => service.Cancel(999));
        }
    }
}