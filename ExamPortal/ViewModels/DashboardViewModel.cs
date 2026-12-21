namespace ExamPortal.ViewModels
{
    // Admin and teacher share this model; for a teacher the numbers cover only their own courses
    public class DashboardViewModel
    {
        public int ActiveUserCount { get; set; }
        public int CourseCount { get; set; }
        public int ExamCount { get; set; }
        public int ActiveExamCount { get; set; }
        public int CompletedAttemptCount { get; set; }
        public double AverageScorePercent { get; set; }
    }
}
