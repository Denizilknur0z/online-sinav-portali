using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    // Admin form for creating and updating teacher/student accounts
    public class UserFormViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Field_FullName")]
        [Required(ErrorMessage = "Error_FullNameRequired")]
        public string FullName { get; set; }

        [Display(Name = "Field_StudentNumber")]
        public string StudentNumber { get; set; }

        [Display(Name = "Field_UserName")]
        [Required(ErrorMessage = "Error_UserNameRequired")]
        public string UserName { get; set; }

        [Display(Name = "Field_Role")]
        [Required(ErrorMessage = "Error_RoleRequired")]
        public string Role { get; set; }

        [Display(Name = "Field_Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
