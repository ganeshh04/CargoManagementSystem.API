using CargoManagementSystem.Tests.Tests;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace CargoManagementSystem.Tests.Integration
{
    public class BookingIdempotencyIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public BookingIdempotencyIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("TestScheme");
        }

        [Fact]
        public async Task SameIdempotencyKey_ReturnsSameResponse_NoDuplicateBooking()
        {
            var key = Guid.NewGuid().ToString();
            var payload = new
            {
                customerName = "Integration Test Customer",
                customerId = 1,
                origin = "MUM",
                destination = "DUB",
                weight = 250,
                pieces = 1,
                cargoType = "General",
                description = "Integration test",
                shippingCost = 0,
                flightId = 7,
                uldId = 1
            };

            _client.DefaultRequestHeaders.Remove("Idempotency-Key");
            _client.DefaultRequestHeaders.Add("Idempotency-Key", key);

            var firstResponse = await _client.PostAsJsonAsync("/api/bookings", payload);
            var firstBody = await firstResponse.Content.ReadAsStringAsync();

            var secondResponse = await _client.PostAsJsonAsync("/api/bookings", payload);
            var secondBody = await secondResponse.Content.ReadAsStringAsync();

            Assert.Equal(firstResponse.StatusCode, secondResponse.StatusCode);
            Assert.Equal(firstBody, secondBody);
        }

        [Fact]
        public async Task SameIdempotencyKey_DifferentPayload_ReturnsConflict()
        {
            var key = Guid.NewGuid().ToString();

            var payload1 = new { customerName = "A", customerId = 1, origin = "MUM", destination = "DUB", weight = 100, pieces = 1, cargoType = "General", description = "x", shippingCost = 0, flightId = 7, uldId = 1 };
            var payload2 = new { customerName = "A", customerId = 1, origin = "MUM", destination = "DUB", weight = 999, pieces = 1, cargoType = "General", description = "x", shippingCost = 0, flightId = 7, uldId = 1 };

            _client.DefaultRequestHeaders.Remove("Idempotency-Key");
            _client.DefaultRequestHeaders.Add("Idempotency-Key", key);

            await _client.PostAsJsonAsync("/api/bookings", payload1);
            var conflictResponse = await _client.PostAsJsonAsync("/api/bookings", payload2);

            Assert.Equal(HttpStatusCode.Conflict, conflictResponse.StatusCode);
        }
    }
}