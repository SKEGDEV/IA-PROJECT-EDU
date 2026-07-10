using Microsoft.Data.Sqlite;

namespace IA_API_PROJECT_EDU.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS userStory (
                storyId INTEGER PRIMARY KEY AUTOINCREMENT,
                storyUserIdentificator TEXT NOT NULL,
                storyName TEXT NOT NULL,
                storyAsDeveloper TEXT,
                storyTo TEXT DEFAULT '',
                storyPointsCalculated INTEGER DEFAULT 0,
                storyStartDate TEXT NOT NULL,
                storyEndDate TEXT
            );

            CREATE TABLE IF NOT EXISTS storyAcceptanceCriteria (
                criteriaId INTEGER PRIMARY KEY AUTOINCREMENT,
                storyId INTEGER NOT NULL,
                criteriaDescription TEXT NOT NULL,
                FOREIGN KEY (storyId) REFERENCES userStory(storyId)
            );
            """;

        await command.ExecuteNonQueryAsync();
    }
}
