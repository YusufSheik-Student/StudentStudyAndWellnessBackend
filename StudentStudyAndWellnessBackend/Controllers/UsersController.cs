using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellness.Services;
using StudentStudyAndWellnessBackend.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _userService = new UserService(connectionString);
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] User user)
        {
            _userService.AddUser(user);
            return Ok(new { message = "User added successfully" });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User user)
        {
            user.UserId = id;
            _userService.UpdateUser(user);
            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            _userService.DeleteUser(id);
            return Ok(new { message = "User deleted successfully" });
        }
    }
}
