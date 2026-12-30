using System.Net;

namespace TeamBridge.Api.Middleware;

public class ErrorResponse
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public int Status { get; init; }
    public string Error { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? Code { get; init; }
    public string Path { get; init; } = string.Empty;

    public static ErrorResponse Create(HttpContext context, HttpStatusCode status, string error, string message, string? code = null) =>
        new()
        {
            Status = (int)status,
            Error = error,
            Message = message,
            Code = code,
            Path = context.Request.Path
        };

    public Task WriteAsync(HttpContext context)
    {
        context.Response.StatusCode = Status;
        return context.Response.WriteAsJsonAsync(this);
    }
}
