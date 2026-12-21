using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExamPortal.ViewModels
{
    public class CourseFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Field_CourseCode")]
        [Required(ErrorMessage = "Error_CodeRequired")]
        [StringLength(20, ErrorMessage = "Error_CodeTooLong")]
        public string Code { get; set; }

        [Display(Name = "Field_CourseName")]
        [Required(ErrorMessage = "Error_CourseNameRequired")]
        [StringLength(100, ErrorMessage = "Error_CourseNameTooLong")]
        public string Name { get; set; }

        [Display(Name = "Field_Teacher")]
        [Required(ErrorMessage = "Error_TeacherRequired")]
        public string TeacherId { get; set; }

        public List<SelectListItem> Teachers { get; set; }
    }
}
