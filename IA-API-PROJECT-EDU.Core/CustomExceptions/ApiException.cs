using IA_API_PROJECT_EDU.Core.DTOs;

namespace IA_API_PROJECT_EDU.Core.CustomExceptions;

public class ApiException : Exception
{
    public int StatusCode { get; }
    public string UserErrorMessage { get; }
    public List<ErrorDetailDTO> Errors { get; }

    public ApiException(int statusCode, string userErrorMessage, List<ErrorDetailDTO>? errors = null)
        : base(userErrorMessage)
    {
        StatusCode = statusCode;
        UserErrorMessage = userErrorMessage;
        Errors = errors ?? [];
    }
}
