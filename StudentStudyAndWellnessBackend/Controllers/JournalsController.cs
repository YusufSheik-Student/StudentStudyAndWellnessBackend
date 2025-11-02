using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellness.Services;
using StudentStudyAndWellnessBackend.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalsController : ControllerBase
    {
        private readonly JournalService _journalService;

        public JournalsController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _journalService = new JournalService(connectionString);
        }

        [HttpGet("{userId}")]
        public IActionResult GetJournals(int userId)
        {
            var journals = _journalService.GetJournalsByUser(userId);
            return Ok(journals);
        }

        [HttpPost]
        public IActionResult AddJournal([FromBody] Journal journal)
        {
            _journalService.AddJournal(journal);
            return Ok(new { message = "Journal added successfully" });
        }
    }
}
