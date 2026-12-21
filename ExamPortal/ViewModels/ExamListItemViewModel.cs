using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Exam list row (dates are local time)
    public class ExamListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CourseName { get; set; }
        public ExamType ExamType { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public int DurationMinutes { get; set; }
        public int QuestionCount { get; set; }
        public int TotalPoints { get; set; }
        public bool IsActive { get; set; }
        public bool ResultsPublished { get; set; }
    }
}
