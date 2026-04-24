using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace UserManagementApi.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log the incoming request
            _logger.LogInformation("Handling request: {Method} {Path}", 
                context.Request.Method, context.Request.Path);

            await _next(context);

            // Log the outgoing response
            _logger.LogInformation("Finished handling request. Status Code: {StatusCode}", 
                context.Response.StatusCode);
        }
    }
}
