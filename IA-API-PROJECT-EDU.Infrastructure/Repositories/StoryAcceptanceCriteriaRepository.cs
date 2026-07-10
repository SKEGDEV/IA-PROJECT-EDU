using Microsoft.Data.Sqlite;
using IA_API_PROJECT_EDU.Core.Interfaces;

namespace IA_API_PROJECT_EDU.Infrastructure.Repositories;

public class StoryAcceptanceCriteriaRepository : IStoryAcceptanceCriteriaRepository
{
    private readonly string _connectionString;

    public StoryAcceptanceCriteriaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task CreateAsync(int storyId, string criteriaDescription)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO storyAcceptanceCriteria (criteriaDescription)
            VALUES ($criteriaDescription);
            """;

        command.Parameters.AddWithValue("$criteriaDescription", criteriaDescription);

        await command.ExecuteNonQueryAsync();
    }
}
