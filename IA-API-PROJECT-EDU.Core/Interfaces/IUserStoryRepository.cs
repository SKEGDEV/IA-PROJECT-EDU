namespace IA_API_PROJECT_EDU.Core.Interfaces;

public interface IUserStoryRepository
{
    Task<int> CreateAsync(string storyUserIdentificator, string storyName, string storyDescription, string storyStartDate);
}
