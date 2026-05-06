namespace task.Middlewares;

/// <summary>
/// Миддлвее для логирования входящих api запросов.
/// </summary>
/// <param name="logger">Логгер.</param>
public class RequestLoggerMiddleware(ILogger<RequestLoggerMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        logger.LogInformation(
            "Входящий api запрос: {method}, {path}",
            context.Request.Method,
            context.Request.Path);

        await next(context);

        logger.LogInformation("Входящий api запрос выполнен: {method}, {path}",
            context.Request.Method,
            context.Request.Path);
    }
}
