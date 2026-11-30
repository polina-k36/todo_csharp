using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.Api.Services.Auth;
using Todo.Api.Services.CurrentUser;
using Todo.Api.Services.Tasks;

namespace Todo.Api.Controllers.Tasks
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly ITasksService _taskService;


        public TasksController(ITasksService taskService)
        {
            _taskService = taskService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasks();

            return Ok(tasks);
        }

    }
}
