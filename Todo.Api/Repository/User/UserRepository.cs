using MySql.Data.MySqlClient;
using System.Data;
using Todo.Api.DTOs.Users;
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
                        insert into users (name, email, password_hash, role)
                        values (@Name, @Email, @PasswordHash, @Role);
                        """;

            await using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", userDto.Name);
            command.Parameters.AddWithValue("@Email", userDto.Email);
            command.Parameters.AddWithValue("@PasswordHash", userDto.PasswordHash);
            command.Parameters.AddWithValue("@Role", userDto.Role);

            await command.ExecuteNonQueryAsync();

            return new Entities.User
            {
                Id = (int)command.LastInsertedId,
                Name = userDto.Name,
                Email = userDto.Email
            };
        }
        public async Task<Entities.User?> GetById(int userId)
        {
            const string sql = """
                        select
                        id_user, name, email from users
                        where id_user = @Id
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Id", userId);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Entities.User
            {
                Id = reader.GetInt32("id_user"),
                Name = reader.GetString("name"),
                Email = reader.GetString("email"),
            };
        }

        public async Task<string?> GetRoleById(int id)
        {
            const string sql = "select role from users where id_user = @Id;";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return await command.ExecuteScalarAsync() as string;
        }

        public async Task<List<UserListItemDto>> GetAll()
        {
            const string sql = "select id_user, name, email, role from users order by id_user;";
            var users = new List<UserListItemDto>();

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new UserListItemDto
                {
                    Id = reader.GetInt32("id_user"),
                    Name = reader.GetString("name"),
                    Email = reader.GetString("email"),
                    Role = reader.GetString("role")
                });
            }

            return users;
        }

        public async Task<Entities.User?> GetByEmail(string email)
        {
            const string sql = """
                        select
                        id_user, name, email, password_hash from users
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
                Email = reader.GetString("email"),
                PasswordHash = reader.GetString("password_hash")
            };
        }

    }
}
