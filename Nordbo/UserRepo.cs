namespace Nordbo;
using Components.Models;
using Npgsql;


public class UserRepo
{
    private readonly NpgsqlDataSource _dataSource;
    public UserRepo(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }
    
    
    
    public async Task<UserEntity> GetUserByUserNameAsync(string userName)
    {
        await using var cmd = _dataSource.CreateCommand(
            "SELECT id, username, password_hash FROM users WHERE username = @username");
        cmd.Parameters.AddWithValue("@username", userName);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        
        
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new UserEntity
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
        };
    }
}