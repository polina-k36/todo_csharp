
using MySql.Data.MySqlClient;
using System.Data;

namespace Todo.Api.Repository.Session
{
    public class SessionRepository
    {
        private readonly string _connectionString;

        public SessionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task Create(Entities.Session session)
        {
            const string sql = """
                        insert into sessions (id_user, token_hash, expires_at)
                        values (@UserId, @TokenHash, @ExpiresAt);
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserId", session.UserId);
            command.Parameters.AddWithValue("@TokenHash", session.TokenHash);
            command.Parameters.AddWithValue("@ExpiresAt", session.ExpiresAt);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<Entities.User?> Rotate(string tokenHash, string newTokenHash)
        {
            const string sql = """
                        select u.id_user, u.name, u.email
                        from sessions s
                        join users u on u.id_user = s.id_user
                        where s.token_hash = @TokenHash and s.expires_at > UTC_TIMESTAMP();
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@TokenHash", tokenHash);

            Entities.User user;
            await using (var reader = await command.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    return null;

                user = new Entities.User
                {
                    Id = reader.GetInt32("id_user"),
                    Name = reader.GetString("name"),
                    Email = reader.GetString("email")
                };
            }

            const string update = """
                        update sessions
                        set token_hash = @NewTokenHash
                        where token_hash = @TokenHash and expires_at > UTC_TIMESTAMP();
                        """;

            await using var updateCommand = new MySqlCommand(update, connection);
            updateCommand.Parameters.AddWithValue("@TokenHash", tokenHash);
            updateCommand.Parameters.AddWithValue("@NewTokenHash", newTokenHash);

            return await updateCommand.ExecuteNonQueryAsync() == 1 ? user : null;
        }

        public async Task Delete(string tokenHash)
        {
            const string sql = "delete from sessions where token_hash = @TokenHash;";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@TokenHash", tokenHash);

            await command.ExecuteNonQueryAsync();
        }
    }
}
