using MySql.Data.MySqlClient;
using System.Data;
using Todo.Api.DTOs.Categories;
using Category = Todo.Api.Entities.Category;
using Todo.Api.Services.Auth;

namespace Todo.Api.Services.Categories
{
    public class CategoriesService : ICategoriesService
    {
        private readonly string _connectionString;
        private readonly IAuthService _authService;

        public CategoriesService(string connectionString, IAuthService authService)
        {
            _connectionString = connectionString;
            _authService = authService;
        }

        private int UserId => _authService.GetCurrentUserId()
            ?? throw new UnauthorizedAccessException("Invalid user ID");

        public async Task<List<Category>> GetAllCategories()
        {
            int userId = UserId;
            var categories = new List<Category>();

            const string sql = """
                        select id_category, title_category, description, id_user
                        from categories
                        where id_user is null or id_user = @UserId
                        order by id_category;
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserId", userId);

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                categories.Add(new Category
                {
                    Id = reader.GetInt32("id_category"),
                    Title = reader.GetString("title_category"),
                    Description = reader.IsDBNull("description") ? null : reader.GetString("description"),
                    UserId = reader.IsDBNull("id_user") ? null : reader.GetInt32("id_user")
                });
            }

            return categories;
        }

        public async Task<Category> Create(SaveCategoryDto dto)
        {
            int userId = UserId;
            const string sql = """
                        insert into categories (title_category, description, id_user)
                        values (@Title, @Description, @UserId);
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Title", dto.Title);
            command.Parameters.AddWithValue("@Description", dto.Description);
            command.Parameters.AddWithValue("@UserId", userId);

            await command.ExecuteNonQueryAsync();

            return new Category
            {
                Id = (int)command.LastInsertedId,
                Title = dto.Title,
                Description = dto.Description,
                UserId = userId
            };
        }

        public async Task<bool> Update(int id, SaveCategoryDto dto)
        {
            int userId = UserId;
            const string sql = """
                        update categories
                        set title_category = @Title, description = @Description
                        where id_category = @Id and id_user = @UserId;
                        """;

            var settings = new MySqlConnectionStringBuilder(_connectionString)
            {
                UseAffectedRows = false
            };

            await using var connection = new MySqlConnection(settings.ConnectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Title", dto.Title);
            command.Parameters.AddWithValue("@Description", dto.Description);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@UserId", userId);

            return await command.ExecuteNonQueryAsync() == 1;
        }

        public async Task<bool> Delete(int id)
        {
            int userId = UserId;
            const string sql = """
                        delete from categories
                        where id_category = @Id and id_user = @UserId;
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@UserId", userId);

            return await command.ExecuteNonQueryAsync() == 1;
        }
    }
}
