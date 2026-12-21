using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Display(Name = "Field_CurrentPassword")]
        [Required(ErrorMessage = "Error_PasswordRequired")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Display(Name = "Field_NewPassword")]
        [Required(ErrorMessage = "Error_PasswordRequired")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Field_ConfirmPassword")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Error_PasswordMismatch")]
        public string ConfirmPassword { get; set; }
    }
}
