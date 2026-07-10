using System.ComponentModel.DataAnnotations;

namespace IA_API_PROJECT_EDU.Core.DTOs;

public class CriteriaDTO
{
    [Required(ErrorMessage = "VAL003")]
    public string CriteriaDescription { get; set; } = string.Empty;
}
