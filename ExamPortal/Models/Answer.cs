namespace ExamPortal.Models
{
    // Öğrencinin bir soruya verdiği cevap
    public class Answer
    {
        public int Id { get; set; }
        public int AttemptId { get; set; }
        public Attempt Attempt { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public string SelectedOption { get; set; }   // A/B/C/D, boşsa null
        public bool IsCorrect { get; set; }
        public int EarnedPoints { get; set; }
    }
}
