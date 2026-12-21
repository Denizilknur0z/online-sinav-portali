namespace ExamPortal.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string TeacherId { get; set; }
        public ApplicationUser Teacher { get; set; }
        public bool IsArchived { get; set; }

        public List<CourseEnrollment> Enrollments { get; set; }
        public List<Exam> Exams { get; set; }
    }
}
