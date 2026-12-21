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
        public List<TakeOptionViewModel> Options { get; set; }   // in the order shown to this student
        public int Points { get; set; }
        public string Selected { get; set; }          // previously saved answer
    }

    // Letter is the stored answer value (A-D); the label shown on screen follows the displayed position
    public class TakeOptionViewModel
    {
        public string Letter { get; set; }
        public string Text { get; set; }
    }
}
