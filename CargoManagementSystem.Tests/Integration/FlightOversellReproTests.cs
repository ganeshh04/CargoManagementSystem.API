using CargoManagementSystem.Tests.Tests;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using Xunit.Abstractions;

namespace CargoManagementSystem.Tests.Integration
{
    public class FlightOversellReproTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public FlightOversellReproTests(CustomWebApplicationFactory factory, ITestOutputHelper output)
        {
            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("TestScheme");
            _output = output;
        }

        [Fact]
        public async Task TwoParallelBookings_CannotBothFitOnTheFlight()
        {
            var payload = new
            {
                customerName = "Oversell Test",
                customerId = 1,
                origin = "KUL",
                destination = "LHR",
                weight = 600,
                pieces = 1,
                cargoType = "GEN",
                description = "OVERSELL-TEST",
                shippingCost = 0,
                flightId = 5,
                shippingSpeed = "Standard"
            };

            // Both requests start together, so they overlap inside the service
            var first = _client.PostAsJsonAsync("/api/bookings", payload);
            var second = _client.PostAsJsonAsync("/api/bookings", payload);
            var responses = await Task.WhenAll(first, second);


            foreach (var r in responses)
            {
                var body = await r.Content.ReadAsStringAsync();
                _output.WriteLine($"{(int)r.StatusCode}: {body}");
            }

            var successes = responses.Count(r => r.StatusCode == HttpStatusCode.OK);
            _output.WriteLine($"Successful bookings: {successes}");

            // Only one 600kg booking fits in 1000kg
            Assert.Equal(1, successes);


        }
    }
}