using System.Diagnostics;
using IA_API_PROJECT_EDU.Core.DTOs;
using IA_API_PROJECT_EDU.Core.Dictionaries;
using IA_API_PROJECT_EDU.Core.CustomExceptions;

namespace IA_API_PROJECT_EDU.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiException ex)
        {
            await HandleApiExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            await HandleUnknownExceptionAsync(context, ex);
        }
    }

    private static async Task HandleApiExceptionAsync(HttpContext context, ApiException ex)
    {
        context.Response.StatusCode = ex.StatusCode;
        context.Response.ContentType = "application/json";

        var response = new StandardResponseDTO<object>
        {
            StatusCode = ex.StatusCode,
            Success = false,
            Message = "AUT000",
            Data = null,
            Errors = ex.Errors,
            UserErrorMessage = ex.UserErrorMessage,
            ErrorTraceId = Activity.Current?.Id ?? context.TraceIdentifier,
            ErrorDateTimeEvent = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private static async Task HandleUnknownExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var response = new StandardResponseDTO<object>
        {
            StatusCode = 500,
            Success = false,
            Message = "AUT000",
            Data = null,
            Errors =
            [
                new ErrorDetailDTO
                {
                    ErrorCode = "AUT000",
                    ErrorComponent = "Middleware",
                    ErrorMessage = ex.Message
                }
            ],
            UserErrorMessage = ResponseMessages.Messages["AUT000"],
            ErrorTraceId = Activity.Current?.Id ?? context.TraceIdentifier,
            ErrorDateTimeEvent = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
