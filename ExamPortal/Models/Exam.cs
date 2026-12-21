namespace ExamPortal.Models
{
    public class Exam
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public ExamType ExamType { get; set; }

        // All dates are stored as UTC and converted to local time on screen
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public int DurationMinutes { get; set; }
        public int PassScore { get; set; }              // pass score (percent)

        public bool IsActive { get; set; }              // published to students
        public bool ResultsPublished { get; set; }      // results published to students
        public bool ShuffleQuestions { get; set; }      // show the questions in a different order per attempt
        public bool ShuffleOptions { get; set; }        // show the options of each question in a different order per attempt
        public bool ShowCorrectAnswers { get; set; }    // show correct answers in the published result
        public DateTime CreatedAt { get; set; }

        // Questions belong directly to the exam (no question bank)
        public List<Question> Questions { get; set; }
        public List<ExamAssignment> Assignments { get; set; }
    }
}
