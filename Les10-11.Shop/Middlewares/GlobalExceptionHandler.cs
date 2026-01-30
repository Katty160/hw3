using System.Text.Json;

namespace BestCourses.WebApi.Middlewares;

public class GlobalExceptionHandler : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var error = new Error
            {
                Message = ex.Message,
                StackTrace = ex.StackTrace,
            };
            
            context.Response.StatusCode = ex switch
            {
                ArgumentException => 400,
                _ => 500
            };
            context.Response.ContentType = "application/json";
            var errorJson = JsonSerializer.Serialize(error);
            await context.Response.WriteAsync(errorJson);
        }
    }
}

public class Error
{
    public string Message { get; set; }
    public string StackTrace { get; set; }
}