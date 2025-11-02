using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellness.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly NoteService _noteService;

        public NotesController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _noteService = new NoteService(connectionString);
        }

        [HttpGet("{userId}")]
        public IActionResult GetNotes(int userId)
        {
            var notes = _noteService.GetNotesByUser(userId);
            return Ok(notes);
        }

        [HttpPost]
        public IActionResult AddNote([FromBody] Note note)
        {
            _noteService.AddNote(note);
            return Ok(new { message = "Note added successfully" });
        }
    }
}
