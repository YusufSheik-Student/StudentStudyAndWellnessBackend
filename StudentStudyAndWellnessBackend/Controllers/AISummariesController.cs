using Microsoft.AspNetCore.Mvc;
using StudentStudyAndWellnessBackend.Models;
using StudentStudyAndWellnessBackend.Services;

namespace StudentStudyAndWellnessBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AISummariesController : ControllerBase
    {
        private readonly AISummaryService _aiSummaryService;

        public AISummariesController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("StudentWellnessDB");
            _aiSummaryService = new AISummaryService(connectionString);
        }

        // ========================
        // GET ALL SUMMARIES
        // ========================
        [HttpGet]
        public IActionResult GetAllSummaries()
        {
            var summaries = _aiSummaryService.GetAllSummaries();
            return Ok(summaries);
        }

        // ========================
        // GET SINGLE SUMMARY BY ID
        // ========================
        [HttpGet("id/{summaryId}")]
        public IActionResult GetSummaryById(int summaryId)
        {
            var summary = _aiSummaryService.GetSummaryById(summaryId);
            if (summary == null)
                return NotFound(new { message = "Summary not found" });

            return Ok(summary);
        }

        // ========================
        // GET SUMMARY BY SOURCE TYPE & ID
        // ========================
        [HttpGet("source/{sourceType}/{sourceId}")]
        public IActionResult GetSummaryBySource(string sourceType, int sourceId)
        {
            var summary = _aiSummaryService.GetSummaryBySource(sourceType, sourceId);
            if (summary == null)
                return NotFound(new { message = "No summary found for this source" });

            return Ok(summary);
        }

        // ========================
        // ADD NEW SUMMARY
        // ========================
        [HttpPost]
        public IActionResult AddSummary([FromBody] AISummary summary)
        {
            if (summary == null)
                return BadRequest(new { message = "Invalid summary data" });

            summary.CreatedAt = DateTime.Now;
            _aiSummaryService.AddSummary(summary);

            return Ok(new { message = "AI Summary added successfully" });
        }

        // ========================
        // DELETE SUMMARY
        // ========================
        [HttpDelete("{summaryId}")]
        public IActionResult DeleteSummary(int summaryId)
        {
            var existing = _aiSummaryService.GetSummaryById(summaryId);
            if (existing == null)
                return NotFound(new { message = "Summary not found" });

            _aiSummaryService.DeleteSummary(summaryId);
            return Ok(new { message = "AI Summary deleted successfully" });
        }
    }
}
