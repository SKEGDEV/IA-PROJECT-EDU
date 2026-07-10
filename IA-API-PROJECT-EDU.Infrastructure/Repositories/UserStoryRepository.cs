using Microsoft.Data.Sqlite;
using IA_API_PROJECT_EDU.Core.Interfaces;

namespace IA_API_PROJECT_EDU.Infrastructure.Repositories;

public class UserStoryRepository : IUserStoryRepository
{
    private readonly string _connectionString;

    public UserStoryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> CreateAsync(string storyUserIdentificator, string storyName, string storyDescription, string storyStartDate)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO userStory (storyUserIdentificator, storyName, storyAsDeveloper, storyTo, storyPointsCalculated, storyStartDate, storyEndDate)
            VALUES ($userIdentificator, $storyName, $storyDescription, '', 0, $startDate, NULL);
            SELECT last_insert_rowid();
            """;

        command.Parameters.AddWithValue("$userIdentificator", storyUserIdentificator);
        command.Parameters.AddWithValue("$storyName", storyName);
        command.Parameters.AddWithValue("$storyDescription", storyDescription);
        command.Parameters.AddWithValue("$startDate", storyStartDate);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
}
