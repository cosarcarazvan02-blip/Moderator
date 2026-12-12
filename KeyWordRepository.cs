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

    public async Task<List<string>> GetAllAsync()
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Keyword FROM Keywords";

        using var reader = await cmd.ExecuteReaderAsync();
        var list = new List<string>();

        while (await reader.ReadAsync())
            list.Add(reader.GetString(0));

        return list;
    }

    public async Task<bool> AddAsync(string keyword)
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT OR IGNORE INTO Keywords (Keyword) VALUES (@k)";
        cmd.Parameters.AddWithValue("@k", keyword);

        int rows = await cmd.ExecuteNonQueryAsync();
        return rows == 1;
    }

      public async Task<bool> DeleteAsync(string keyword)
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Keywords WHERE Keyword = @k";
        cmd.Parameters.AddWithValue("@k", keyword);

        int rows = await cmd.ExecuteNonQueryAsync();
        return rows == 1;
    }
}