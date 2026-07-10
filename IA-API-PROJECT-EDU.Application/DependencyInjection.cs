using Microsoft.Extensions.DependencyInjection;
using IA_API_PROJECT_EDU.Core.Interfaces;
using IA_API_PROJECT_EDU.Infrastructure.Repositories;
using IA_API_PROJECT_EDU.Infrastructure;
using IA_API_PROJECT_EDU.Application.Services;

namespace IA_API_PROJECT_EDU.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IUserStoryRepository>(_ => new UserStoryRepository(connectionString));
        services.AddSingleton<IStoryAcceptanceCriteriaRepository>(_ => new StoryAcceptanceCriteriaRepository(connectionString));
        services.AddScoped<UserStoryService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(string connectionString)
    {
        await DatabaseInitializer.InitializeAsync(connectionString);
    }
}
