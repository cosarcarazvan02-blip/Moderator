using Microsoft.Data.Sqlite;

namespace ModeratorApp;

public sealed class KeywordRepository
{
    private static readonly Lazy<KeywordRepository> _instance =
        new(() => new KeywordRepository());

    public static KeywordRepository Instance => _instance.Value;

    private readonly string _cs = "Data Source=blocked.db";

    private KeywordRepository() { }

    public async Task InitializeAsync()
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Keywords (
                Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
            );";

        await cmd.ExecuteNonQueryAsync();
    }
}