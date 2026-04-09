using System;

namespace WebApi.Middleware;

public class ExceptionMiddleWare(RequestDelegate next, ILogger<ExceptionMiddleWare> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        var method = context.Request.Method;
        var path = context.Request.Path;

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогии истисноӣ: {Method} {Path}", method, path);
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Хатогии дохилии сервер рух дод" });
        }
        finally
        {
            var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;
            logger.LogInformation("[{Method}] {Path} — {Duration}ms | Status: {Status}",
                method, path, duration, context.Response.StatusCode);

            // Навиштан ба файли log.txt
            var logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {method} {path} | {duration:F0}ms | {context.Response.StatusCode}{Environment.NewLine}";
            await File.AppendAllTextAsync("Logs/log.txt", logLine);
        }
    }
}