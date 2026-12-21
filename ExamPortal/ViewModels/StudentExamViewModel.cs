using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Exam card on the student home page
    public class StudentExamViewModel
    {
        public Exam Exam { get; set; }
        public Attempt Attempt { get; set; }
        public string State { get; set; }    // Upcoming, Open, InProgress, Completed, Missed
    }
}
