namespace ExamPortal.Models
{
    // One student's attempt at one exam. Created by the server; start and deadline use server time.
    public class Attempt
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime DeadlineAt { get; set; }        // personal deadline
        public DateTime? SubmittedAt { get; set; }      // null means the exam is still in progress
        public int Score { get; set; }
        public int TotalPoints { get; set; }
        public bool Passed { get; set; }
        public List<Answer> Answers { get; set; }
    }
}
