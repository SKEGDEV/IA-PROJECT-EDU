namespace IA_API_PROJECT_EDU.Core.Interfaces;

public interface IStoryAcceptanceCriteriaRepository
{
    Task CreateAsync(int storyId, string criteriaDescription);
}
