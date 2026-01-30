namespace BestCourses.WebApi.Middlewares;

public class LoggerMiddleware : IMiddleware
{
    private readonly ILogger<LoggerMiddleware> _logger;

    public LoggerMiddleware(ILogger<LoggerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // request (before endpoint)
        _logger.LogInformation($"Request: [{context.Request.Method}] {context.Request.Path}, {context.Request.QueryString}");
        
        await next(context); // next middleware
        
        // response (after endpoint)
        _logger.LogInformation($"Response status: [{context.Response.StatusCode}]");
    }
}