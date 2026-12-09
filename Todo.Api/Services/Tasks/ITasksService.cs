using Todo.Api.DTOs.Tasks;

namespace Todo.Api.Services.Tasks
{
    public interface ITasksService
    {
        Task<List<Entities.Task>> GetAllTasks();
        Task<List<Entities.Task>> GetTasksByCategory(int categoryId);
        Task<Entities.Task?> GetTaskById(int id);
        Task<Entities.Task> Create(CreateTaskDto task);
        Task<Entities.Task?> Update(int id, UpdateTaskDto task);
        Task<bool> Delete(int id);
    }
}
