using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Todo.Api.Controllers.Tasks
{
    public class TasksController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            return Ok("");
        }

    }
}
