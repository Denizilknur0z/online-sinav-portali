using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Exam assignment page: the course students and which of them are assigned
    public class ExamAssignViewModel
    {
        public Exam Exam { get; set; }
        public List<ApplicationUser> Students { get; set; }
        public List<string> AssignedIds { get; set; }
    }
}
