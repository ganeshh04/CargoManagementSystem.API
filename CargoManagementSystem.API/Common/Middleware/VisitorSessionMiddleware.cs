namespace CargoManagementSystem.API.Common.Middleware
{
    public class VisitorSessionMiddleware
    {
        private readonly RequestDelegate _next;
        private const string CookieName = "cargo_visitor_id";

        public VisitorSessionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Check if visitor already has a session cookie
            if (!context.Request.Cookies.ContainsKey(CookieName))
            {
                // Generate a new unique visitor ID
                var visitorId = Guid.NewGuid().ToString("N");

                // Set cookie — 30 days, HTTP only, not accessible from JS
                context.Response.Cookies.Append(CookieName, visitorId, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Strict
                });

                // Make the visitor ID available to the rest of the pipeline
                context.Items["VisitorId"] = visitorId;
            }
            else
            {
                context.Items["VisitorId"] = context.Request.Cookies[CookieName];
            }

            await _next(context);
        }
    }
}