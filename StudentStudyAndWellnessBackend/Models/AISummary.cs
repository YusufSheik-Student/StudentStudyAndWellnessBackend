using System;

namespace StudentStudyAndWellnessBackend.Models
{
    public class AISummary
    {
        public int SummaryId { get; set; }
        public string SourceType { get; set; } // 'note' or 'journal'
        public int SourceId { get; set; }
        public string SummaryText { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
