using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellness.Services;
using StudentStudyAndWellnessBackend.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlashcardsController : ControllerBase
    {
        private readonly FlashcardService _flashcardService;

        public FlashcardsController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _flashcardService = new FlashcardService(connectionString);
        }

        [HttpGet("{summaryId}")]
        public IActionResult GetFlashcards(int summaryId)
        {
            var cards = _flashcardService.GetFlashcardsBySummary(summaryId);
            return Ok(cards);
        }

        [HttpPost]
        public IActionResult AddFlashcard([FromBody] Flashcard card)
        {
            _flashcardService.AddFlashcard(card);
            return Ok(new { message = "Flashcard added successfully" });
        }
    }
}
