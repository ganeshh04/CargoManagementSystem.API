using System.Diagnostics;

namespace CargoManagementSystem.API.Common.Middleware
{
    public class ResponseTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseTimeMiddleware> _logger;

        public ResponseTimeMiddleware(RequestDelegate next,
            ILogger<ResponseTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                stopwatch.Stop();
                var elapsed = stopwatch.ElapsedMilliseconds;

                // Add response time as a header — visible in browser DevTools
                context.Response.Headers["X-Response-Time-Ms"] = elapsed.ToString();

                // Log slow requests — anything over 1 second is worth knowing about
                if (elapsed > 1000)
                    _logger.LogWarning(
                        "Slow request: {Method} {Path} took {Elapsed}ms",
                        context.Request.Method,
                        context.Request.Path,
                        elapsed);
                else
                    _logger.LogInformation(
                        "{Method} {Path} completed in {Elapsed}ms",
                        context.Request.Method,
                        context.Request.Path,
                        elapsed);

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}