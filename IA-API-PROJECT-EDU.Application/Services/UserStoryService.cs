using IA_API_PROJECT_EDU.Core.DTOs;
using IA_API_PROJECT_EDU.Core.Dictionaries;
using IA_API_PROJECT_EDU.Core.Interfaces;
using IA_API_PROJECT_EDU.Core.CustomExceptions;

namespace IA_API_PROJECT_EDU.Application.Services;

public class UserStoryService
{
    private readonly IUserStoryRepository _userStoryRepository;
    private readonly IStoryAcceptanceCriteriaRepository _criteriaRepository;

    public UserStoryService(IUserStoryRepository userStoryRepository, IStoryAcceptanceCriteriaRepository criteriaRepository)
    {
        _userStoryRepository = userStoryRepository;
        _criteriaRepository = criteriaRepository;
    }

    public async Task<StandardResponseDTO<object>> CreateStoryAsync(CreateStoryRequestDTO request)
    {
        try
        {
            var userIdentificator = Guid.NewGuid().ToString();
            var startDate = DateTime.UtcNow.ToString("o");

            var storyId = await _userStoryRepository.CreateAsync(
                userIdentificator,
                request.StoryName,
                request.StoryDescription,
                startDate
            );

            foreach (var criteria in request.StoryCriteria)
            {
                await _criteriaRepository.CreateAsync(storyId, criteria.CriteriaDescription);
            }

            return new StandardResponseDTO<object>
            {
                StatusCode = 200,
                Success = true,
                Message = "OK001",
                Data = null,
                Errors = [],
                UserErrorMessage = string.Empty,
                ErrorTraceId = string.Empty,
                ErrorDateTimeEvent = default
            };
        }
        catch (ApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ApiException(500, ResponseMessages.Messages["AUT000"],
            [
                new ErrorDetailDTO
                {
                    ErrorCode = "AUT000",
                    ErrorComponent = "UserStoryService",
                    ErrorMessage = ex.Message
                }
            ]);
        }
    }
}
