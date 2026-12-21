using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        [Display(Name = "Soru")]
        [Required(ErrorMessage = "Soru metni giriniz!")]
        public string Text { get; set; }

        [Display(Name = "A şıkkı")]
        [Required(ErrorMessage = "A şıkkını giriniz!")]
        public string OptionA { get; set; }

        [Display(Name = "B şıkkı")]
        [Required(ErrorMessage = "B şıkkını giriniz!")]
        public string OptionB { get; set; }

        [Display(Name = "C şıkkı")]
        [Required(ErrorMessage = "C şıkkını giriniz!")]
        public string OptionC { get; set; }

        [Display(Name = "D şıkkı")]
        [Required(ErrorMessage = "D şıkkını giriniz!")]
        public string OptionD { get; set; }

        [Display(Name = "Doğru şık")]
        [Required(ErrorMessage = "Doğru şıkkı seçiniz!")]
        [RegularExpression("^[ABCD]$", ErrorMessage = "Doğru şık A, B, C veya D olmalıdır!")]
        public string CorrectOption { get; set; }

        [Display(Name = "Puan")]
        [Range(1, 100, ErrorMessage = "Puan 1 ile 100 arasında olmalıdır!")]
        public int Points { get; set; }
    }
}
