using System.Net;
using System.Text.Json;
using Serilog;

namespace Listably.WebApi.Middleware;

public class ProblemDetailsMiddleware
{
    private readonly RequestDelegate _next;

    public ProblemDetailsMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            if (context.Response.StatusCode is >= 400 and < 600 && !context.Response.HasStarted)
            {
                var problem = new
                {
                    type = $"https://httpstatuses.io/{context.Response.StatusCode}",
                    title = ((HttpStatusCode)context.Response.StatusCode).ToString(),
                    status = context.Response.StatusCode,
                    detail = "See response body for details"
                };
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
        catch (FluentValidation.ValidationException ex)
        {
            Log.Warning("Validation error on {Path}: {Errors}",
                context.Request.Path,
                ex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));

            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/problem+json";
            var problem = new
            {
                type = "https://httpstatuses.io/400",
                title = "Validation Error",
                status = 400,
                errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled exception on {Path} {Method}", context.Request.Path, context.Request.Method);

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/problem+json";
            var problem = new
            {
                type = "https://httpstatuses.io/500",
                title = "Internal Server Error",
                status = 500,
                detail = context.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment()
                    ? ex.Message : "An unexpected error occurred"
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
