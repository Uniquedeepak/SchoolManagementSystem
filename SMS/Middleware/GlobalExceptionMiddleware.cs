using System.Net;
using System.Text.Json;

namespace SMS.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";

            // ================= CUSTOM HANDLING =================
            if (ex is ArgumentException)
            {
                status = HttpStatusCode.BadRequest;
                message = ex.Message;
            }
            else if (ex is KeyNotFoundException)
            {
                status = HttpStatusCode.NotFound;
                message = ex.Message;
            }
            else if (ex is InvalidOperationException)
            {
                status = HttpStatusCode.BadRequest;
                message = ex.Message;
            }

            var response = new
            {
                success = false,
                status = (int)status,
                message,
                detail = ex.InnerException?.Message
            };

            string json = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)status;

            return context.Response.WriteAsync(json);
        }
    }
}
