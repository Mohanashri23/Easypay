using System.Net;
using System.Text.Json;

namespace EasypayAPI.Helpers
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger
            <ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                // Continue to next middleware
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex,
                    "An error occurred: {Message}",
                    ex.Message);

                // Return friendly error
                await HandleExceptionAsync(
                    context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType =
                "application/json";

            var statusCode = exception switch
            {
                KeyNotFoundException =>
                    HttpStatusCode.NotFound,
                UnauthorizedAccessException =>
                    HttpStatusCode.Unauthorized,
                ArgumentException =>
                    HttpStatusCode.BadRequest,
                _ => HttpStatusCode.InternalServerError
            };

            context.Response.StatusCode =
                (int)statusCode;

            var response = new
            {
                statusCode = (int)statusCode,
                message = GetFriendlyMessage(exception),
                detail = exception.Message
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy =
                    JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer
                .Serialize(response, options);

            await context.Response.WriteAsync(json);
        }

        private static string GetFriendlyMessage(
            Exception exception)
        {
            return exception switch
            {
                KeyNotFoundException =>
                    "The requested data was not found",
                UnauthorizedAccessException =>
                    "You are not authorized",
                ArgumentException =>
                    "Invalid input provided",
                _ => "An unexpected error occurred"
            };
        }
    }
}