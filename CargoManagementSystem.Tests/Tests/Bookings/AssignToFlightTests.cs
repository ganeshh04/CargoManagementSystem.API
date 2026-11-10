using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.Notifications.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Strategies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CargoManagementSystem.Tests.Tests.Bookings
{
    public class AssignToFlightTests
    {
        // A fresh, empty database for every test, so tests never affect each other
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        // Seeds one flight and one booking, saves them, returns both
        private static (Flight flight, Booking booking) Seed(
            AppDbContext context,
            decimal flightFree,
            BookingStatus status,
            decimal weight,
            int? bookingFlightId = null)
        {
            var flight = new Flight
            {
                FlightNumber = "TEST1",
                RemainingCapacity = flightFree,
                Status = FlightStatus.Scheduled
                // add any other required Flight fields here if the build complains
            };
            context.Flights.Add(flight);

            var booking = new Booking
            {
                AWBNumber = "232-00000001",
                CustomerName = "Test",
                Origin = "NAG",
                Destination = "PUN",
                Weight = weight,
                BookingStatus = status,
                FlightId = bookingFlightId
                // add any other required Booking fields here if the build complains
            };
            context.Bookings.Add(booking);

            context.SaveChanges();
            return (flight, booking);
        }

        private static BookingService CreateService(AppDbContext context, Mock<IBookingRepository> repo)
        {
            var notifications = new Mock<NotificationService>(MockBehavior.Loose, null!, null!);
            var logger = new Mock<ILogger<BookingService>>();
            var pricing = new Mock<IPricingStrategyFactory>();
            var dispatcher = new Mock<IDomainEventDispatcher>();

            return new BookingService(
                repo.Object,
                notifications.Object,
                context,
                logger.Object,
                pricing.Object,
                dispatcher.Object);
        }

        private static Mock<IBookingRepository> RepoReturning(Booking booking)
        {
            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            return repo;
        }
        private static Flight AddFlight(AppDbContext context, string number, decimal free)
        {
            var flight = new Flight
            {
                FlightNumber = number,
                RemainingCapacity = free,
                Status = FlightStatus.Scheduled
                // same extra required fields as in Seed
            };
            context.Flights.Add(flight);
            context.SaveChanges();
            return flight;
        }

        [Fact]
        public async Task Assign_PendingBooking_DeductsCapacityOnce()
        {
            // Arrange
            using var context = CreateContext();
            var (flight, booking) = Seed(context, flightFree: 500, BookingStatus.Pending, weight: 100);

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            var service = CreateService(context, repo);

            // Act
            var result = await service.AssignToFlight(
                booking.Id, new AssignFlightDto { FlightId = flight.Id, ULDId = null });

            // Assert
            Assert.Equal(400, flight.RemainingCapacity);
            Assert.Equal(BookingStatus.AssignedToFlight, result.BookingStatus);
            Assert.Equal(flight.Id, result.FlightId);
        }


        //[Fact]
        //public async Task Assign_SameFlightAgain_DoesNotDeductTwice()
        //{
        //    // Arrange: 400 free, because this booking's 100 kg is already reserved
        //    using var context = CreateContext();
        //    var (flight, booking) = Seed(context, flightFree: 400, BookingStatus.AssignedToFlight, weight: 100);
        //    booking.FlightId = flight.Id;
        //    context.SaveChanges();

        //    var repo = new Mock<IBookingRepository>();
        //    repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
        //    repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        //    var service = CreateService(context, repo);

        //    // Act: the same request again
        //    var result = await service.AssignToFlight(
        //        booking.Id, new AssignFlightDto { FlightId = flight.Id, ULDId = null });

        //    // Assert: nothing changed
        //    Assert.Equal(400, flight.RemainingCapacity);
        //    Assert.Equal(BookingStatus.AssignedToFlight, result.BookingStatus);
        //    Assert.Equal(flight.Id, result.FlightId);
        //}

        [Fact]
        public async Task Assign_PendingBookingAlreadyOnThisFlight_DoesNotDeductTwice()
        {
            // CreateBooking already reserved this booking's 100 kg: flight shows 400 free
            using var context = CreateContext();
            var (flight, booking) = Seed(context, flightFree: 400, BookingStatus.Pending, weight: 100);
            booking.FlightId = flight.Id;
            context.SaveChanges();
            var service = CreateService(context, RepoReturning(booking));

            var result = await service.AssignToFlight(
                booking.Id, new AssignFlightDto { FlightId = flight.Id, ULDId = null });

            Assert.Equal(400, flight.RemainingCapacity);
            Assert.Equal(BookingStatus.AssignedToFlight, result.BookingStatus);
            Assert.Equal(flight.Id, result.FlightId);
        }

        [Fact]
        public async Task Assign_ToDifferentFlight_MovesCapacity()
        {
            // Arrange: booking holds 100 kg on flight A (400 free). Flight B has 500 free.
            using var context = CreateContext();
            var (flightA, booking) = Seed(context, flightFree: 400, BookingStatus.AssignedToFlight, weight: 100);
            booking.FlightId = flightA.Id;
            var flightB = AddFlight(context, "TEST2", free: 500);
            context.SaveChanges();

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            var service = CreateService(context, repo);

            // Act: move the booking to flight B
            var result = await service.AssignToFlight(
                booking.Id, new AssignFlightDto { FlightId = flightB.Id, ULDId = null });

            // Assert: A gets 100 back, B gives 100 up, booking now on B
            Assert.Equal(500, flightA.RemainingCapacity);
            Assert.Equal(400, flightB.RemainingCapacity);
            Assert.Equal(flightB.Id, result.FlightId);
            Assert.Equal(BookingStatus.AssignedToFlight, result.BookingStatus);
        }

        [Fact]
        public async Task Assign_InsufficientCapacity_ThrowsAndChangesNothing()
        {
            // Arrange: flight has 50 free, booking needs 100
            using var context = CreateContext();
            var (flight, booking) = Seed(context, flightFree: 50, BookingStatus.Pending, weight: 100);

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            var service = CreateService(context, repo);

            // Act + Assert: it must throw
            await Assert.ThrowsAsync<BusinessException>(() =>
                service.AssignToFlight(
                    booking.Id, new AssignFlightDto { FlightId = flight.Id, ULDId = null }));

            // Nothing changed
            Assert.Equal(50, flight.RemainingCapacity);
            Assert.Equal(BookingStatus.Pending, booking.BookingStatus);
            Assert.Null(booking.FlightId);
        }

        [Theory]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Expired)]
        [InlineData(BookingStatus.Delivered)]
        [InlineData(BookingStatus.InTransit)]
        public async Task Assign_BlockedStatus_Throws(BookingStatus blocked)
        {
            // Arrange: plenty of capacity, so only the status can cause the failure
            using var context = CreateContext();
            var (flight, booking) = Seed(context, flightFree: 500, blocked, weight: 100);

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            var service = CreateService(context, repo);

            // Act + Assert
            await Assert.ThrowsAsync<BusinessException>(() =>
                service.AssignToFlight(
                    booking.Id, new AssignFlightDto { FlightId = flight.Id, ULDId = null }));

            Assert.Equal(500, flight.RemainingCapacity);
            Assert.Equal(blocked, booking.BookingStatus);
        }

        [Fact]
        public async Task Assign_UnknownBooking_ThrowsNotFound()
        {
            using var context = CreateContext();
            var (flight, _) = Seed(context, flightFree: 500, BookingStatus.Pending, weight: 100);

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Booking?)null);
            var service = CreateService(context, repo);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                service.AssignToFlight(
                    999, new AssignFlightDto { FlightId = flight.Id, ULDId = null }));
        }

        [Fact]
        public async Task Assign_UnknownFlight_ThrowsNotFound()
        {
            using var context = CreateContext();
            var (_, booking) = Seed(context, flightFree: 500, BookingStatus.Pending, weight: 100);

            var repo = new Mock<IBookingRepository>();
            repo.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
            var service = CreateService(context, repo);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                service.AssignToFlight(
                    booking.Id, new AssignFlightDto { FlightId = 9999, ULDId = null }));

            Assert.Equal(BookingStatus.Pending, booking.BookingStatus);
        }

       
    }
}