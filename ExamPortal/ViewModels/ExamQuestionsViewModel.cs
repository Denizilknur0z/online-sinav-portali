using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    public class ExamQuestionsViewModel
    {
        public Exam Exam { get; set; }
        public List<Question> Questions { get; set; }
        public bool Locked { get; set; }   // questions cannot be changed once a student has taken the exam
    }
}
