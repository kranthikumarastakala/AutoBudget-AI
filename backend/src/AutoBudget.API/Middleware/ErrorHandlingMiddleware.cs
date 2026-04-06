using System.Net;
using System.Text.Json;
using AutoBudget.Core.Exceptions;

namespace AutoBudget.API.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new { error = "", message = "" };

        switch (exception)
        {
            case BusinessException ex:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = new { error = "BusinessException", message = ex.Message };
                break;
            case ValidationException ex:
                context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                response = new { error = "ValidationException", message = ex.Message };
                break;
            case NotFoundException ex:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response = new { error = "NotFoundException", message = ex.Message };
                break;
            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response = new { error = "InternalServerError", message = "An unexpected error occurred" };
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
