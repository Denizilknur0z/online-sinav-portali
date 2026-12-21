namespace ExamPortal.Models
{
    // Bir öğrencinin bir sınava girişi
    public class Attempt
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int Score { get; set; }
        public int TotalPoints { get; set; }
        public List<Answer> Answers { get; set; }
    }
}
