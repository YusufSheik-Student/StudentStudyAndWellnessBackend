namespace StudentStudyAndWellnessBackend.Models
{
    public class Flashcard
    {
        public int FlashcardId { get; set; }
        public int SummaryId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string TopicTag { get; set; }
    }
}
