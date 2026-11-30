using Org.BouncyCastle.Bcpg;
using Todo.Api.DTOs.Tasks;

namespace Todo.Api.Services.Tasks
{
    public interface ITasksService
    {
        Task<List<Entities.Task>> GetAllTasks();
        Entities.Task? GetTaskById(int id);
        Entities.Task? GetTaskByName(string name);
        Entities.Task Create(CreateTaskDto task);
        Entities.Task? Update(int id, UpdateTaskDto task);
        Entities.Task? Delete(int id);
    }
}
