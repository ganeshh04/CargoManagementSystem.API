using CargoManagementSystem.API.Modules.AIAssistant.DTOs;
using CargoManagementSystem.API.Modules.PublicCapacity.DTOs;
using CargoManagementSystem.API.Modules.PublicCapacity.Services;
using CargoManagementSystem.API.Modules.PublicTracking.Services;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using System.Text;

namespace CargoManagementSystem.API.Modules.AIAssistant.Services
{
    public class AIAssistantService
    {
        private readonly PublicCapacityService _capacityService;
        private readonly PublicQuoteService _quoteService;
        private readonly PublicTrackingService _trackingService;
        private readonly IConfiguration _config;
        private readonly ILogger<AIAssistantService> _logger;

        public AIAssistantService(
            PublicCapacityService capacityService,
            PublicQuoteService quoteService,
            PublicTrackingService trackingService,
            IConfiguration config,
            ILogger<AIAssistantService> logger)
        {
            _capacityService = capacityService;
            _quoteService = quoteService;
            _trackingService = trackingService;
            _config = config;
            _logger = logger;
        }

        public async Task<AIAssistantResponseDto> Ask(AIAssistantRequestDto dto)
        {
            var contextBuilder = new StringBuilder();
            var dataUsed = new List<string>();

            // ── Step 1: gather relevant real-time data ────────────────────

            // Tracking — if AWB number provided
            if (!string.IsNullOrWhiteSpace(dto.AwbNumber))
            {
                try
                {
                    var tracking = await _trackingService.GetByAWB(dto.AwbNumber);
                    contextBuilder.AppendLine("=== SHIPMENT TRACKING ===");
                    contextBuilder.AppendLine($"AWB: {tracking.AwbNumber}");
                    contextBuilder.AppendLine($"Route: {tracking.Origin} → {tracking.Destination}");
                    contextBuilder.AppendLine($"Weight: {tracking.Weight} kg");
                    contextBuilder.AppendLine($"Current Status: {tracking.CurrentStatus}");
                    contextBuilder.AppendLine("Timeline (most recent first):");
                    foreach (var e in tracking.Timeline)
                        contextBuilder.AppendLine(
                            $"  - {e.Status} at {e.Location} ({e.EventTime})");
                    dataUsed.Add("tracking");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Tracking lookup failed for {AWB}: {Error}",
                        dto.AwbNumber, ex.Message);
                    contextBuilder.AppendLine(
                        $"Tracking: No shipment found for AWB {dto.AwbNumber}.");
                }
            }

            // Pricing — if origin, destination and weight provided
            if (!string.IsNullOrWhiteSpace(dto.Origin) &&
                !string.IsNullOrWhiteSpace(dto.Destination) &&
                dto.WeightKg.HasValue)
            {
                try
                {
                    var quote = await _quoteService.CalculateQuote(new PublicQuoteRequestDto
                    {
                        Origin = dto.Origin,
                        Destination = dto.Destination,
                        WeightKg = dto.WeightKg.Value
                    });
                    contextBuilder.AppendLine("=== PRICING QUOTE ===");
                    contextBuilder.AppendLine($"Route: {quote.Origin} → {quote.Destination}");
                    contextBuilder.AppendLine($"Weight: {quote.WeightKg} kg");
                    contextBuilder.AppendLine($"Base rate: ${quote.BaseRatePerKg}/kg");
                    contextBuilder.AppendLine($"Weight charge: ${quote.WeightCharge:F2}");
                    contextBuilder.AppendLine($"Fuel surcharge: ${quote.FuelSurcharge:F2}");
                    contextBuilder.AppendLine($"Security charge: ${quote.SecurityCharge:F2}");
                    contextBuilder.AppendLine($"Tax: ${quote.Tax:F2}");
                    contextBuilder.AppendLine($"TOTAL: ${quote.TotalAmount:F2} {quote.Currency}");
                    dataUsed.Add("pricing");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Quote failed: {Error}", ex.Message);
                    contextBuilder.AppendLine(
                        "Pricing: Could not calculate quote for the given route/weight.");
                }
            }

            // Capacity — always include, cached and fast
            try
            {
                var capacity = await _capacityService.GetCapacitySnapshot();
                contextBuilder.AppendLine("=== FLIGHT AVAILABILITY ===");
                contextBuilder.AppendLine($"As of {capacity.LastUpdated:HH:mm UTC}:");
                foreach (var f in capacity.Flights)
                    contextBuilder.AppendLine(
                        $"  {f.FlightNumber}: {f.Origin}→{f.Destination} " +
                        $"dep {f.DepartureTime:dd MMM HH:mm} — {f.AvailabilityStatus}");
                if (!capacity.Flights.Any())
                    contextBuilder.AppendLine(
                        "  No upcoming flights in the next 14 days.");
                dataUsed.Add("capacity");
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Capacity lookup failed: {Error}", ex.Message);
            }
            var context = contextBuilder.ToString();
            if (context.Length > 2000)
                context = context.Substring(0, 2000) + "...";

            // ── Step 2: build the full prompt ────────────────────────────
            var fullPrompt =
                "You are a helpful cargo booking assistant for KargIQ Airlines. " +
                "Answer the user's question using ONLY the real-time data provided below. " +
                "Be concise, friendly, and professional. " +
                "If the data does not contain enough information to answer, say so honestly. " +
                "Never invent prices, flight numbers, or tracking information. " +
                "Format currency as USD with 2 decimal places.\n\n" +
                $"Real-time data:\n{contextBuilder}\n\n" +
                $"User question: {dto.Message}";

            // ── Step 3: call Gemini ───────────────────────────────────────
            var apiKey = _config["Gemini:ApiKey"]
                ?? throw new InvalidOperationException(
                    "Gemini API key not configured. Add Gemini:ApiKey to appsettings.json.");

            var model = _config["Gemini:Model"] ?? "gemini-2.0-flash";


            var googleAI = new GoogleAI(apiKey);
            var geminiModel = googleAI.GenerativeModel(model);

            var requestOptions = new GenerationConfig
            {
                MaxOutputTokens = 500  // limit response length = faster response
            };

            _logger.LogInformation(
                "Calling Gemini with {DataSources} data sources.",
                string.Join(", ", dataUsed));
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            //var response = await geminiModel.GenerateContent(fullPrompt);
            var response = await geminiModel.GenerateContent("Say hello in one sentence.");
            var reply = response.Text ?? "I was unable to generate a response.";

           

            return new AIAssistantResponseDto
            {
                Reply = reply,
                DataUsed = string.Join(", ", dataUsed)
            };
        }
    }
}