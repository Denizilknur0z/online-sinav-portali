namespace ExamPortal.ViewModels
{
    public class DashboardViewModel
    {
        public int ExamCount { get; set; }
        public int ActiveExamCount { get; set; }
        public int QuestionCount { get; set; }
        public int StudentCount { get; set; }
        public int AttemptCount { get; set; }
        public double AverageScorePercent { get; set; }
    }
}
