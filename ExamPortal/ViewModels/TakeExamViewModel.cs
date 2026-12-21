namespace ExamPortal.ViewModels
{
    // Student exam screen: this model never contains the correct answer
    public class TakeExamViewModel
    {
        public int AttemptId { get; set; }
        public string Title { get; set; }
        public int RemainingSeconds { get; set; }     // remaining time calculated by the server
        public List<TakeQuestionViewModel> Questions { get; set; }
    }

    public class TakeQuestionViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public int Points { get; set; }
        public string Selected { get; set; }          // previously saved answer
    }
}
