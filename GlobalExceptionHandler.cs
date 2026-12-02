using Microsoft.AspNetCore.Diagnostics;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception ex, CancellationToken ct)
    {
        _logger.LogError(ex, "Unhandled error");

        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new
        {
            status = 500,
            message = "Something went wrong. Please try again later."
        }, ct);

        return true;
    }
}