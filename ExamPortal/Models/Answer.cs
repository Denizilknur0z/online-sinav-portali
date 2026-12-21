namespace ExamPortal.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public int AttemptId { get; set; }
        public Attempt Attempt { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public string SelectedOption { get; set; }   // A/B/C/D, null if left blank
        public bool IsCorrect { get; set; }
        public int EarnedPoints { get; set; }
    }
}
