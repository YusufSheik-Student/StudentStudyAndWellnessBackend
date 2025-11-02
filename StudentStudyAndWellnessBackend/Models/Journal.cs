using System;

namespace StudentStudyAndWellnessBackend.Models
{
    public class Journal
    {
        public int JournalId { get; set; }
        public int UserId { get; set; }
        public string EntryText { get; set; }
        public string Sentiment { get; set; }
        public decimal MoodScore { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
