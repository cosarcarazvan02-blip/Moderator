using Microsoft.Data.Sqlite;
using Spectre.Console;
namespace ModeratorApp;

public sealed class ModerationLogRepository
{
    private static readonly Lazy<ModerationLogRepository> _instance =
        new(() => new ModerationLogRepository());

    public static ModerationLogRepository Instance => _instance.Value;

    private readonly string _cs = "Data Source=blocked.db";

    private ModerationLogRepository() { }

    public async Task InitializeAsync()
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Moderations (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                CreatedAt TEXT NOT NULL,
                Text      TEXT NOT NULL,
                Verdict   TEXT NOT NULL
            );";

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task LogAsync(ModerationResult result)
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Moderations (CreatedAt, Text, Verdict) VALUES (@d, @t, @v)";
        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("o"));
        cmd.Parameters.AddWithValue("@t", result.Text);
        cmd.Parameters.AddWithValue("@v", result.Verdict.ToString());

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<ModerationLogEntry>> GetRecentAsync(int count)
    {
        using var con = new SqliteConnection(_cs);
        await con.OpenAsync();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT CreatedAt, Text, Verdict FROM Moderations ORDER BY Id DESC LIMIT @n";
        cmd.Parameters.AddWithValue("@n", count);

        using var reader = await cmd.ExecuteReaderAsync();
        var list = new List<ModerationLogEntry>();

        while (await reader.ReadAsync())
        {
            DateTime data = DateTime.Parse(reader.GetString(0));
            string text = reader.GetString(1);
            Verdict verdict = Enum.Parse<Verdict>(reader.GetString(2));
            list.Add(new ModerationLogEntry(data, text, verdict));
        }

        return list;
    }
}