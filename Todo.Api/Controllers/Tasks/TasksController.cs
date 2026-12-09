using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo.Api.DTOs.Tasks;
using Todo.Api.Services.Tasks;
using TaskStatus = Todo.Api.Enums.TaskStatus;

namespace Todo.Api.Controllers.Tasks
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly ITasksService _taskService;

        public TasksController(ITasksService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasks();

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _taskService.GetTaskById(id);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetTasksByCategory(int categoryId)
        {
            var tasks = await _taskService.GetTasksByCategory(categoryId);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            try
            {
                var task = await _taskService.Create(dto);
                return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            try
            {
                var task = await _taskService.Update(id, dto);
                if (task == null)
                    return NotFound();

                return Ok(task);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{taskId}/complete")]
        public Task<IActionResult> Complete(int taskId)
        {
            return Update(taskId, new UpdateTaskDto { Status = TaskStatus.DONE });
        }

        [HttpPatch("{taskId}/incomplete")]
        public Task<IActionResult> Incomplete(int taskId)
        {
            return Update(taskId, new UpdateTaskDto { Status = TaskStatus.TODO });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _taskService.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}
