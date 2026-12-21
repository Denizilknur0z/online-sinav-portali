using ExamPortal.Models;

namespace ExamPortal.ViewModels
{
    public class CourseStudentsViewModel
    {
        public Course Course { get; set; }
        public List<ApplicationUser> Enrolled { get; set; }
        public List<ApplicationUser> Available { get; set; }   // students that can still be added to the course
    }
}
