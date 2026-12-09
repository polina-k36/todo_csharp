using MySql.Data.MySqlClient;
using System.Data;
using Todo.Api.DTOs.Tasks;
using Todo.Api.Enums;
using Todo.Api.Services.Auth;

namespace Todo.Api.Services.Tasks
{
    public class TasksService: ITasksService
    {

        private readonly string _connectionString;
        private readonly IAuthService _authService;
        public TasksService(string connectionString, IAuthService authService)
        {
            _connectionString = connectionString;
            _authService = authService;
        }

        public Task<List<Entities.Task>> GetAllTasks()
        {
            return GetTasks(null);
        }

        public Task<List<Entities.Task>> GetTasksByCategory(int categoryId)
        {
            return GetTasks(categoryId);
        }

        private async Task<List<Entities.Task>> GetTasks(int? categoryId)
        {
            int userId = _authService.GetCurrentUserId()
                ?? throw new UnauthorizedAccessException("Invalid user ID claim");
            var tasks = new List<Entities.Task>();

            const string sql = """
                        select
                            id_task AS Id,
                            title_task AS Title,
                            description AS Description,
                            status AS Status,
                            priority AS Priority,
                            due_date AS DueDate,
                            completed_at AS CompletedAt,
                            created_at AS CreatedAt,
                            updated_at AS UpdatedAt,
                            id_user AS UserId,
                            id_category AS CategoryId
                        from tasks
                        where id_user = @UserId
                            and (@CategoryId is null or id_category = @CategoryId);
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@CategoryId", categoryId);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tasks.Add(new Entities.Task
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title"),
                    Description = reader.IsDBNull("Description")
                        ? null
                        : reader.GetString("Description"),
                    Status = reader.GetString("Status"),
                    Priority = reader.GetString("Priority"),
                    DueDate = reader.IsDBNull("DueDate") ? null : reader.GetDateTime("DueDate"),
                    CompletedAt = reader.IsDBNull("CompletedAt")
                        ? null
                        : reader.GetDateTime("CompletedAt"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    UpdatedAt = reader.GetDateTime("UpdatedAt"),
                    UserId = reader.GetInt32("UserId"),
                    CategoryId = reader.IsDBNull("CategoryId")
                        ? null
                        : reader.GetInt32("CategoryId")
                });
            }

            return tasks;
        }
        public async Task<Entities.Task?> GetTaskById(int id)
        {
            int userId = _authService.GetCurrentUserId()
                ?? throw new UnauthorizedAccessException("Invalid user ID claim");

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            return await GetTaskById(id, userId, connection);
        }

        private async Task<Entities.Task?> GetTaskById(
            int id, int userId, MySqlConnection connection, MySqlTransaction? transaction = null)
        {
            const string sql = """
                        select
                            id_task AS Id,
                            title_task AS Title,
                            description AS Description,
                            status AS Status,
                            priority AS Priority,
                            due_date AS DueDate,
                            completed_at AS CompletedAt,
                            created_at AS CreatedAt,
                            updated_at AS UpdatedAt,
                            id_user AS UserId,
                            id_category AS CategoryId
                        from tasks
                        where id_user = @UserId and id_task = @TaskId;
                        """;

            await using var command = new MySqlCommand(sql, connection, transaction);

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TaskId", id);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Entities.Task
            {
                Id = reader.GetInt32("Id"),
                Title = reader.GetString("Title"),
                Description = reader.IsDBNull("Description")
                        ? null
                        : reader.GetString("Description"),
                Status = reader.GetString("Status"),
                Priority = reader.GetString("Priority"),
                DueDate = reader.IsDBNull("DueDate") ? null : reader.GetDateTime("DueDate"),
                CompletedAt = reader.IsDBNull("CompletedAt")
                        ? null
                        : reader.GetDateTime("CompletedAt"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                UpdatedAt = reader.GetDateTime("UpdatedAt"),
                UserId = reader.GetInt32("UserId"),
                CategoryId = reader.IsDBNull("CategoryId")
                        ? null
                        : reader.GetInt32("CategoryId")
            };
        }
        public async Task<Entities.Task> Create(CreateTaskDto task)
        {
            int userId = _authService.GetCurrentUserId()
                ?? throw new UnauthorizedAccessException("Invalid user ID claim");

            const string sql = """
                        insert into tasks
                            (title_task, description, status, priority, due_date, created_at, updated_at, id_user, id_category)
                        values
                            (@Title, @Description, 'TODO', @Priority, @DueDate, UTC_TIMESTAMP(), UTC_TIMESTAMP(), @UserId, @CategoryId);
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            if (task.CategoryId is int categoryId)
                await CheckCategory(categoryId, userId, connection, transaction);

            await using var command = new MySqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@Title", task.Title);
            command.Parameters.AddWithValue("@Description", task.Description);
            command.Parameters.AddWithValue("@Priority", (task.Priority ?? TaskPriority.NONE).ToString());
            command.Parameters.AddWithValue("@DueDate", task.DueDate);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@CategoryId", task.CategoryId);

            await command.ExecuteNonQueryAsync();
            var createdTask = await GetTaskById((int)command.LastInsertedId, userId, connection, transaction)
                ?? throw new InvalidOperationException("Task was not found after creation");

            await transaction.CommitAsync();
            return createdTask;
        }

        public async Task<Entities.Task?> Update(int id, UpdateTaskDto task)
        {
            int userId = _authService.GetCurrentUserId()
                ?? throw new UnauthorizedAccessException("Invalid user ID claim");

            const string sql = """
                        update tasks
                        set title_task = coalesce(@Title, title_task),
                            description = coalesce(@Description, description),
                            completed_at = case
                                when @Status is null then completed_at
                                when @Status = 'DONE' then coalesce(completed_at, UTC_TIMESTAMP())
                                else null
                            end,
                            status = coalesce(@Status, status),
                            priority = coalesce(@Priority, priority),
                            due_date = coalesce(@DueDate, due_date),
                            id_category = coalesce(@CategoryId, id_category),
                            updated_at = UTC_TIMESTAMP()
                        where id_user = @UserId and id_task = @TaskId;
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            if (task.CategoryId is int categoryId)
            {
                if (await GetTaskById(id, userId, connection, transaction) == null)
                    return null;

                await CheckCategory(categoryId, userId, connection, transaction);
            }

            await using var command = new MySqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@Title", task.Title);
            command.Parameters.AddWithValue("@Description", task.Description);
            command.Parameters.AddWithValue("@Status", task.Status?.ToString());
            command.Parameters.AddWithValue("@Priority", task.Priority?.ToString());
            command.Parameters.AddWithValue("@DueDate", task.DueDate);
            command.Parameters.AddWithValue("@CategoryId", task.CategoryId);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TaskId", id);

            await command.ExecuteNonQueryAsync();
            var updatedTask = await GetTaskById(id, userId, connection, transaction);
            await transaction.CommitAsync();
            return updatedTask;
        }

        private async Task CheckCategory(
            int categoryId, int userId, MySqlConnection connection, MySqlTransaction transaction)
        {
            const string sql = """
                        select id_category from categories
                        where id_category = @CategoryId and (id_user is null or id_user = @UserId)
                        for update;
                        """;

            await using var command = new MySqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@CategoryId", categoryId);
            command.Parameters.AddWithValue("@UserId", userId);

            if (await command.ExecuteScalarAsync() == null)
                throw new InvalidDataException("Category not found");
        }

        public async Task<bool> Delete(int id)
        {
            int userId = _authService.GetCurrentUserId()
                ?? throw new UnauthorizedAccessException("Invalid user ID claim");

            const string sql = "delete from tasks where id_user = @UserId and id_task = @TaskId;";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TaskId", id);

            return await command.ExecuteNonQueryAsync() == 1;
        }
    }
}
