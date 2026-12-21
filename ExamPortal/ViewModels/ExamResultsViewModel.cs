using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    // Teacher: results page of one exam
    public class ExamResultsViewModel
    {
        public Exam Exam { get; set; }
        public List<Attempt> Submitted { get; set; }
        public List<Attempt> InProgress { get; set; }
        public List<ApplicationUser> NotParticipated { get; set; }
        public double Average { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public double PassRate { get; set; }
    }
}
