using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    public class QuestionFormViewModel
    {
        public int Id { get; set; }
        public int ExamId { get; set; }

        [Display(Name = "Field_QuestionText")]
        [Required(ErrorMessage = "Error_QuestionTextRequired")]
        public string Text { get; set; }

        [Display(Name = "Field_OptionA")]
        [Required(ErrorMessage = "Error_OptionARequired")]
        public string OptionA { get; set; }

        [Display(Name = "Field_OptionB")]
        [Required(ErrorMessage = "Error_OptionBRequired")]
        public string OptionB { get; set; }

        [Display(Name = "Field_OptionC")]
        [Required(ErrorMessage = "Error_OptionCRequired")]
        public string OptionC { get; set; }

        [Display(Name = "Field_OptionD")]
        [Required(ErrorMessage = "Error_OptionDRequired")]
        public string OptionD { get; set; }

        [Display(Name = "Field_CorrectOption")]
        [Required(ErrorMessage = "Error_CorrectRequired")]
        [RegularExpression("^[ABCD]$", ErrorMessage = "Error_CorrectInvalid")]
        public string CorrectOption { get; set; }

        [Display(Name = "Field_Points")]
        [Range(1, 100, ErrorMessage = "Error_PointsRange")]
        public int Points { get; set; }
    }
}
