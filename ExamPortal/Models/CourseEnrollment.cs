namespace ExamPortal.Models
{
    // Which student is enrolled in which course
    public class CourseEnrollment
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public string StudentId { get; set; }
        public ApplicationUser Student { get; set; }
    }
}
