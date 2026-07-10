namespace IA_API_PROJECT_EDU.Core.DTOs;

public class ErrorDetailDTO
{
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorComponent { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}
