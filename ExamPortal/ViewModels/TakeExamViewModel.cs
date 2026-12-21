using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Öğrenci: sınav çözme sayfası
    public class TakeExamViewModel
    {
        public Exam Exam { get; set; }
        public DateTime StartedAt { get; set; }
    }
}
