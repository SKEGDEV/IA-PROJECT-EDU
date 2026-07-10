using Microsoft.AspNetCore.Mvc;
using IA_API_PROJECT_EDU.Core.DTOs;
using IA_API_PROJECT_EDU.Application.Services;

namespace IA_API_PROJECT_EDU.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserStoryController : ControllerBase
{
    private readonly UserStoryService _userStoryService;

    public UserStoryController(UserStoryService userStoryService)
    {
        _userStoryService = userStoryService;
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(StandardResponseDTO<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateStory([FromBody] CreateStoryRequestDTO request)
    {
        var result = await _userStoryService.CreateStoryAsync(request);
        return Ok(result);
    }
}
