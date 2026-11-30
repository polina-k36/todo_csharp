using MySql.Data.MySqlClient;
using System.Data;
using Todo.Api.DTOs.Tasks;
using Todo.Api.Services.CurrentUser;

namespace Todo.Api.Services.Tasks
{
    public class TasksService: ITasksService
    {

        private readonly string _connectionString;
        private readonly ICurrentUserService _currentUser;

        public TasksService(string connectionString, ICurrentUserService currentUser)
        {
            _connectionString = connectionString;
            _currentUser = currentUser;
        }

        public async Task<List<Entities.Task>> GetAllTasks()
        {
            int userId = _currentUser.UserId;
            var tasks = new List<Entities.Task>();
            Console.WriteLine(userId);

            const string sql = """
                        select
                            id_tasks AS Id,
                            title_task AS Title,
                            description AS Description,
                            status AS Status,
                            priority AS Priority,
                            due_date AS DueDate,
                            completed_at AS CompletedAt,
                            created_at AS CreatedAt,
                            updated_at AS UpdatedAt,
                            user_id AS UserId,
                            category_id AS CategoryId
                        from tasks
                        where user_id = @UserId;
                        """;

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@UserId", userId);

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
                    DueDate = reader.GetDateTime("DueDate"),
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
        public Entities.Task? GetTaskById(int id) {
            return null;
        }
        public Entities.Task? GetTaskByName(string name)
        {
            return null;
        }
        public Entities.Task Create(CreateTaskDto task) {

            return new Entities.Task();
        }
        public Entities.Task? Update(int id, UpdateTaskDto task) {
            return null;
        }
        public Entities.Task? Delete(int id) {
            return null;
        }
    }
}
