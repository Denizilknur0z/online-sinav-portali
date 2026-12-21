namespace ExamPortal.Models
{
    // Student the exam is assigned to
    public class ExamAssignment
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public string StudentId { get; set; }
        public ApplicationUser Student { get; set; }
    }
}
