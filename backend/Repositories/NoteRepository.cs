using Dapper;
using Microsoft.Data.Sqlite;
using backend.Models;

namespace backend.Repositories;

public class NoteRepository
{
    private readonly string _connectionString;

    public NoteRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqliteConnection CreateConnection() => new(_connectionString);

    public async Task<IEnumerable<Note>> GetAllByUserIdAsync(int userId, string? search, string? sortBy, string? sortOrder)
    {
        using var connection = CreateConnection();

        var sql = "SELECT * FROM Notes WHERE UserId = @UserId";

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Title LIKE @Search OR Content LIKE @Search)";
        }

        var allowedSortColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Title", "CreatedAt", "UpdatedAt" };
        var column = allowedSortColumns.Contains(sortBy ?? "") ? sortBy! : "CreatedAt";
        var order = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
        sql += $" ORDER BY {column} {order}";

        return await connection.QueryAsync<Note>(sql, new
        {
            UserId = userId,
            Search = $"%{search}%"
        });
    }

    public async Task<Note?> GetByIdAsync(int id, int userId)
    {
        using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });
    }

    public async Task<int> CreateAsync(Note note)
    {
        using var connection = CreateConnection();
        return await connection.QuerySingleAsync<int>(@"
            INSERT INTO Notes (Title, Content, UserId)
            VALUES (@Title, @Content, @UserId);
            SELECT last_insert_rowid();",
            note);
    }

    public async Task<bool> UpdateAsync(Note note)
    {
        using var connection = CreateConnection();
        var rows = await connection.ExecuteAsync(@"
            UPDATE Notes SET Title = @Title, Content = @Content, UpdatedAt = datetime('now')
            WHERE Id = @Id AND UserId = @UserId",
            note);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        using var connection = CreateConnection();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });
        return rows > 0;
    }
}
