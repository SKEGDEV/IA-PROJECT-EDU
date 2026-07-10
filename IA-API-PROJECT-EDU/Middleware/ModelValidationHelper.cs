using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using IA_API_PROJECT_EDU.Core.DTOs;
using IA_API_PROJECT_EDU.Core.Dictionaries;

namespace IA_API_PROJECT_EDU.Middleware;

public static class ModelValidationHelper
{
    public static IActionResult CustomValidationResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(e => e.Value?.ValidationState == ModelValidationState.Invalid)
            .SelectMany(e => e.Value!.Errors.Select(error => new ErrorDetailDTO
            {
                ErrorCode = error.ErrorMessage,
                ErrorComponent = e.Key,
                ErrorMessage = ResponseMessages.Messages.TryGetValue(error.ErrorMessage, out var msg) ? msg : error.ErrorMessage
            }))
            .ToList();

        var response = new StandardResponseDTO<object>
        {
            StatusCode = 400,
            Success = false,
            Message = "VAL000",
            Data = null,
            Errors = errors,
            UserErrorMessage = "One or more validation errors occurred.",
            ErrorTraceId = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier,
            ErrorDateTimeEvent = DateTime.UtcNow
        };

        return new BadRequestObjectResult(response);
    }
}
