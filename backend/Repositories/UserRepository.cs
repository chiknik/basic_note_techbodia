using Dapper;
using Microsoft.Data.Sqlite;
using backend.Models;

namespace backend.Repositories;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqliteConnection CreateConnection() => new(_connectionString);

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email", new { Email = email });
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = CreateConnection();
        return await connection.QuerySingleAsync<int>(@"
            INSERT INTO Users (Username, Email, PasswordHash)
            VALUES (@Username, @Email, @PasswordHash);
            SELECT last_insert_rowid();",
            user);
    }
}
