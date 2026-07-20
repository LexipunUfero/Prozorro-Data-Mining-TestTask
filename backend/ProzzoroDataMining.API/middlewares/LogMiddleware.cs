namespace ProzzoroDataMining.middlewares;

public class LogMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<LogMiddleware> logger;

    public LogMiddleware(RequestDelegate next, ILogger<LogMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTime.Now;
        var ip = context.Connection.RemoteIpAddress?.ToString();

        logger.LogInformation(
            "Request {Method} {Path} from IP {IP}",
            context.Request.Method,
            context.Request.Path,
            ip);

        await next(context);

        var duration = DateTime.Now - start;

        logger.LogInformation(
            "{Method} {Path} responded {StatusCode} in {Duration}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            duration.TotalMilliseconds);
    }
}