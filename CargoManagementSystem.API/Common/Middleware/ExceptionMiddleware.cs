using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Common.Responses;
using System.Net;
using System.Text.Json;

namespace CargoManagementSystem.API.Common.Middleware
{
    /// <summary>
    /// Catches every unhandled exception in the app.
    /// Maps each exception type to the correct HTTP status code.
    /// Returns a clean ApiResponse — never leaks stack traces to clients.
    ///
    /// Register in Program.cs as the FIRST middleware:
    ///   app.UseGlobalExceptionHandler();
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Map exception type → HTTP status + response
            var (statusCode, response) = ex switch
            {
                NotFoundException e =>
                    (HttpStatusCode.NotFound,
                     ApiResponse<object>.Fail(e.Message)),

                BusinessException e =>
                    (HttpStatusCode.BadRequest,
                     ApiResponse<object>.Fail(e.Message)),

                ConflictException e =>
                    (HttpStatusCode.Conflict,
                     ApiResponse<object>.Fail(e.Message)),

                ForbiddenException e =>
                    (HttpStatusCode.Forbidden,
                     ApiResponse<object>.Fail(e.Message)),

                UnauthorizedException e =>
                    (HttpStatusCode.Unauthorized,
                     ApiResponse<object>.Fail(e.Message)),

                ValidationException e =>
                    (HttpStatusCode.UnprocessableEntity,
                     ApiResponse<object>.Fail(e.Errors)),

                // Unknown exception — log full details, hide from client
                _ =>
                    (HttpStatusCode.InternalServerError,
                     ApiResponse<object>.Fail(
                         "An unexpected error occurred. Please try again."))
            };

            // Log known exceptions as warnings, unknown as errors
            if (ex is NotFoundException or BusinessException or ConflictException
                    or ForbiddenException or UnauthorizedException or ValidationException)
            {
                _logger.LogWarning(
                    "Handled exception [{Type}]: {Message}",
                    ex.GetType().Name, ex.Message);
            }
            else
            {
                // Real bug — log the full stack trace
                _logger.LogError(ex,
                    "Unhandled exception on {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = (int)statusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(
            this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMiddleware>();
    }
}
