using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellness.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TasksController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _taskService = new TaskService(connectionString);
        }

        [HttpGet("{userId}")]
        public IActionResult GetTasks(int userId)
        {
            var tasks = _taskService.GetTasksByUser(userId);
            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult AddTask([FromBody] Models.Task task)
        {
            _taskService.AddTask(task);
            return Ok(new { message = "Task added successfully" });
        }
    }
}
