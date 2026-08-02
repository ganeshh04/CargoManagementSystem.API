namespace CargoManagementSystem.API.Common.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Prevent browsers from MIME-sniffing the content type
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";

            // Prevent clickjacking — stops your API being loaded in an iframe
            context.Response.Headers["X-Frame-Options"] = "DENY";

            // Force HTTPS for 1 year
            context.Response.Headers["Strict-Transport-Security"] =
                "max-age=31536000; includeSubDomains";

            // Control what browser features are allowed
            context.Response.Headers["Permissions-Policy"] =
                "camera=(), microphone=(), geolocation=()";

            // Remove server identity — don't tell attackers what server you're running
            context.Response.Headers.Remove("Server");
            context.Response.Headers.Remove("X-Powered-By");

            await _next(context);
        }
    }
}