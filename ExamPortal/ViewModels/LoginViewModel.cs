using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    public class LoginViewModel
    {
        [Display(Name = "Field_UserName")]
        [Required(ErrorMessage = "Error_UserNameRequired")]
        public string UserName { get; set; }

        [Display(Name = "Field_Password")]
        [Required(ErrorMessage = "Error_PasswordRequired")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
