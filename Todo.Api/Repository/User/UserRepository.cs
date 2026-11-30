using MySql.Data.MySqlClient;
using System.Data;
using Todo.Api.DTOs.Auth;
using Todo.Api.Entities;

namespace Todo.Api.Repository.User
{
    public class UserRepository: IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(string connectionString) {
            _connectionString = connectionString;
        }
        public async Task<Entities.User?> Create(CreateUserDto userDto)
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            const string query = """
                        INSERT INTO users (name, email, password_hash)
                        VALUES (@Name, @Email, @PasswordHash);
                        """;

            await using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", userDto.Name);
            command.Parameters.AddWithValue("@Email", userDto.Email);
            command.Parameters.AddWithValue("@PasswordHash", userDto.PasswordHash);

            await command.ExecuteNonQueryAsync();

            return new Entities.User
            {
                Id = (int)command.LastInsertedId,
                Name = userDto.Name,
                Email = userDto.Email
            };
        }

        public async Task<Entities.User?> GetByEmail(string email)
        {
            const string sql = """
                        select
                        id_user, name, email from users
                        where email = @Email
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Email", email);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Entities.User
            {
                Id = reader.GetInt32("id_user"),
                Name = reader.GetString("name"),
                Email = reader.GetString("email")
            };
        }

    }
}
