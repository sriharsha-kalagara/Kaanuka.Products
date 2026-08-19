using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Kaanuka.Products.API.Middleware
{
    public sealed class GlobalExceptionHandler(
        Serilog.ILogger logger,
        IProblemDetailsService problemDetails) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // 1) Log with correlation
            logger.Error(exception, "Unhandled exception. TraceId: {TraceId}", httpContext.TraceIdentifier);

            // 2) Map exception → HTTP status + title/type
            var (status, title) = exception switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Request"),
                _ => (StatusCodes.Status500InternalServerError, "Server Error")
            };

            // 3) Build ProblemDetails (don’t leak internals in prod)
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Type = exception.GetType().Name,
                Detail = httpContext.RequestServices
                                     .GetRequiredService<IHostEnvironment>()
                                     .IsDevelopment()
                         ? exception.Message
                         : null,
                Instance = httpContext.Request.Path
            };

            // 4) Enrich universally useful metadata
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;
            problem.Extensions["timestamp"] = DateTime.UtcNow;

            // 5) Write response
            await problemDetails.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
            });

            // Tell the pipeline we handled it
            return true;
        }
    }
}
