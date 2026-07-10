using System.ComponentModel.DataAnnotations;

namespace IA_API_PROJECT_EDU.Core.DTOs;

public class CreateStoryRequestDTO
{
    [Required(ErrorMessage = "VAL001")]
    [RegularExpression(@"^\S+$", ErrorMessage = "VAL002")]
    public string StoryName { get; set; } = string.Empty;

    public string StoryDescription { get; set; } = string.Empty;

    public List<CriteriaDTO> StoryCriteria { get; set; } = [];
}
