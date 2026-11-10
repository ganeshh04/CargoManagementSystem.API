using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Events;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Strategies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace CargoManagementSystem.Tests.Tests.Bookings
{
    public class BookingServiceTests
    {
        private readonly Mock<IBookingRepository> _repoMock;
        private readonly Mock<NotificationService> _notificationMock;
        private readonly Mock<ILogger<BookingService>> _loggerMock;
        private readonly AppDbContext _context;
        private readonly BookingService _service;
        private readonly Mock<IDomainEventDispatcher> _eventDispatcherMock;


        public BookingServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repoMock = new Mock<IBookingRepository>();
            _loggerMock = new Mock<ILogger<BookingService>>();
            _notificationMock = new Mock<NotificationService>(
                MockBehavior.Loose, _context,
                new Mock<ILogger<NotificationService>>().Object);

            var pricingFactory = new PricingStrategyFactory(
                new StandardPricingStrategy(),
                new ExpressPricingStrategy(),
                new BulkPricingStrategy());

            _eventDispatcherMock = new Mock<IDomainEventDispatcher>();

            _service = new BookingService(
                _repoMock.Object,
                _notificationMock.Object,
                _context,
                _loggerMock.Object,
                pricingFactory,
                _eventDispatcherMock.Object);   // ← the field, not a new local mock
        }

        [Fact]
        public async Task CreateBooking_Success_DispatchesBookingCreatedEvent()
        {
            var dto = new CreateBookingDto
            {
                CustomerName = "Test Customer",
                Origin = "KUL",
                Destination = "LHR",
                Weight = 500,
                Pieces = 1
            };

            var result = await _service.CreateBooking(dto, userId: 1);

            _eventDispatcherMock.Verify(d => d.DispatchAsync(
                It.Is<BookingCreatedEvent>(e => e.AWBNumber == result.Value!.AWBNumber)),
                Times.Once);
        }
        // ── Test 1: Valid booking creates successfully ─────────────
        [Fact]
        public async Task CreateBooking_ValidInput_ReturnsSuccess()
        {
            // Arrange
            var dto = new CreateBookingDto
            {
                CustomerName = "Test Customer",
                Origin = "KUL",
                Destination = "LHR",
                Weight = 500,
                Pieces = 5
            };

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Booking>()))
                     .Returns(Task.CompletedTask);
            _repoMock.Setup(r => r.SaveChangesAsync())
                     .Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateBooking(dto, userId: 1);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal("KUL", result.Value.Origin);
            Assert.Equal("LHR", result.Value.Destination);
            Assert.Equal(BookingStatus.Pending, result.Value.BookingStatus);
        }

        

        

        // ── Test 4: Cancelled flight booking fails ─────────────────
        [Fact]
        public async Task CreateBooking_CancelledFlight_ReturnsFail()
        {
            // Arrange — add a cancelled flight to the in-memory DB
            var flight = new Flight
            {
                Id = 1,
                FlightNumber = "MH-001",
                Origin = "KUL",
                Destination = "LHR",
                Status = FlightStatus.Cancelled,
                RemainingCapacity = 1000,
                DepartureTime = DateTime.UtcNow.AddDays(1),
                ArrivalTime = DateTime.UtcNow.AddDays(1).AddHours(13)
            };
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();

            var dto = new CreateBookingDto
            {
                CustomerName = "Test Customer",
                Origin = "KUL",
                Destination = "LHR",
                Weight = 500,
                Pieces = 1,
                FlightId = 1
            };

            // Act
            var result = await _service.CreateBooking(dto, userId: 1);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains(result.Errors,
                e => e.Contains("Cancelled"));
        }

        // ── Test 5: Insufficient capacity fails ────────────────────
        [Fact]
        public async Task CreateBooking_InsufficientCapacity_ReturnsFail()
        {
            // Arrange
            var flight = new Flight
            {
                Id = 2,
                FlightNumber = "MH-002",
                Origin = "KUL",
                Destination = "LHR",
                Status = FlightStatus.Scheduled,
                RemainingCapacity = 100,  // ← only 100kg available
                DepartureTime = DateTime.UtcNow.AddDays(1),
                ArrivalTime = DateTime.UtcNow.AddDays(1).AddHours(13)
            };
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();

            var dto = new CreateBookingDto
            {
                CustomerName = "Test Customer",
                Origin = "KUL",
                Destination = "LHR",
                Weight = 500,  // ← requesting 500kg, only 100 available
                Pieces = 1,
                FlightId = 2
            };

            // Act
            var result = await _service.CreateBooking(dto, userId: 1);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains(result.Errors,
                e => e.Contains("capacity"));
        }
    }
}