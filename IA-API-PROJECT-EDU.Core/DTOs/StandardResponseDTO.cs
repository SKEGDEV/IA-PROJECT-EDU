namespace IA_API_PROJECT_EDU.Core.DTOs;

public class StandardResponseDTO<T>
{
    public int StatusCode { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<ErrorDetailDTO> Errors { get; set; } = [];
    public string UserErrorMessage { get; set; } = string.Empty;
    public string ErrorTraceId { get; set; } = string.Empty;
    public DateTime ErrorDateTimeEvent { get; set; }
}
