using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Yönetici: bir sınavın soru listesi sayfası
    public class ExamQuestionsViewModel
    {
        public Exam Exam { get; set; }
        public List<Question> Questions { get; set; }
    }
}
