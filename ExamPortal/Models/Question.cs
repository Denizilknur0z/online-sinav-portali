namespace ExamPortal.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public string Text { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }   // A/B/C/D
        public int Points { get; set; }

        // Text of an option by its letter (A/B/C/D); used to show answers by text instead of by letter
        public string GetOptionText(string letter)
        {
            switch (letter)
            {
                case "A": return OptionA;
                case "B": return OptionB;
                case "C": return OptionC;
                case "D": return OptionD;
                default: return null;
            }
        }
    }
}
