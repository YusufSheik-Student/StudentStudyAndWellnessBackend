using System;

namespace StudentStudyAndWellnessBackend.Models
{
    public class Task
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReminderTime { get; set; }
        public string RepeatInterval { get; set; }
        public int Progress { get; set; }
        public string Status { get; set; }
    }
}
