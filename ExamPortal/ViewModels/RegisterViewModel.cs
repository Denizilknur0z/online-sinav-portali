using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    // Self-registration: the role cannot be chosen, everyone becomes a Student
    public class RegisterViewModel
    {
        [Display(Name = "Field_FullName")]
        [Required(ErrorMessage = "Error_FullNameRequired")]
        public string FullName { get; set; }

        [Display(Name = "Field_StudentNumber")]
        [Required(ErrorMessage = "Error_StudentNumberRequired")]
        public string StudentNumber { get; set; }

        [Display(Name = "Field_UserName")]
        [Required(ErrorMessage = "Error_UserNameRequired")]
        public string UserName { get; set; }

        [Display(Name = "Field_Password")]
        [Required(ErrorMessage = "Error_PasswordRequired")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Field_ConfirmPassword")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Error_PasswordMismatch")]
        public string ConfirmPassword { get; set; }
    }
}
