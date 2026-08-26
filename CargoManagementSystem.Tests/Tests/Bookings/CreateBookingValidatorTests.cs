using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoManagementSystem.Tests.Tests.Bookings
{
    // Add this test class alongside BookingServiceTests:
    public class CreateBookingValidatorTests
    {
        private readonly CreateBookingValidator _validator = new();

        [Fact]
        public async Task Weight_Negative_FailsValidation()
        {
            // Arrange
            var dto = new CreateBookingDto
            {
                CustomerName = "Test",
                Origin = "KUL",
                Destination = "LHR",
                Weight = -5,
                Pieces = 1
            };

            // Act
            var result = await _validator.ValidateAsync(dto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors,
                e => e.PropertyName == "Weight");
        }

        [Fact]
        public async Task SameOriginDestination_FailsValidation()
        {
            // Arrange
            var dto = new CreateBookingDto
            {
                CustomerName = "Test",
                Origin = "KUL",
                Destination = "KUL",
                Weight = 500,
                Pieces = 1
            };

            // Act
            var result = await _validator.ValidateAsync(dto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors,
                e => e.ErrorMessage.Contains("same"));
        }

        [Fact]
        public async Task ValidInput_PassesValidation()
        {
            var dto = new CreateBookingDto
            {
                CustomerName = "Test Customer",
                Origin = "KUL",
                Destination = "LHR",
                Weight = 500,
                Pieces = 1
            };

            var result = await _validator.ValidateAsync(dto);

            Assert.True(result.IsValid);
        }
    }
}
