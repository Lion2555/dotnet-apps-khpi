using System.Diagnostics;
using IoTTelemetryLab.Data;

namespace IoTTelemetryLab.Middleware;

/// <summary>
/// Власний Middleware, який вимірює час обробки HTTP-запиту та кількість виконаних SQL-команд.
/// </summary>
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var sqlBefore = SqlCommandCounter.Count;

        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation(
            "{Method} {Path} -> {StatusCode} за {Elapsed} мс, SQL-команд: {SqlCount}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            SqlCommandCounter.Count - sqlBefore);
    }
}