using System.ComponentModel.DataAnnotations;
using ExamPortal.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace ExamPortal.ViewModels
{
    public class ExamFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Field_Course")]
        [Range(1, int.MaxValue, ErrorMessage = "Error_CourseRequired")]
        public int CourseId { get; set; }

        [Display(Name = "Field_Title")]
        [Required(ErrorMessage = "Error_TitleRequired")]
        [StringLength(100, ErrorMessage = "Error_TitleTooLong")]
        public string Title { get; set; }

        [Display(Name = "Field_Description")]
        [StringLength(500, ErrorMessage = "Error_DescriptionTooLong")]
        public string Description { get; set; }

        [Display(Name = "Field_ExamType")]
        public ExamType ExamType { get; set; }

        // Entered in local time; the mapping profile converts to and from UTC
        [Display(Name = "Field_StartAt")]
        [Required(ErrorMessage = "Error_StartRequired")]
        [DataType(DataType.DateTime)]
        public DateTime StartAt { get; set; }

        [Display(Name = "Field_EndAt")]
        [Required(ErrorMessage = "Error_EndRequired")]
        [DataType(DataType.DateTime)]
        public DateTime EndAt { get; set; }

        [Display(Name = "Field_Duration")]
        [Range(1, 300, ErrorMessage = "Error_DurationRange")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Field_PassScore")]
        [Range(0, 100, ErrorMessage = "Error_PassScoreRange")]
        public int PassScore { get; set; }

        [Display(Name = "Field_ShuffleQuestions")]
        public bool ShuffleQuestions { get; set; }

        [Display(Name = "Field_ShuffleOptions")]
        public bool ShuffleOptions { get; set; }

        [Display(Name = "Field_ShowCorrect")]
        public bool ShowCorrectAnswers { get; set; }

        public List<SelectListItem> Courses { get; set; }

        // Business rule validation: the end must be after the start
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndAt <= StartAt)
            {
                var localizer = (IStringLocalizer<SharedResource>)validationContext.GetService(typeof(IStringLocalizer<SharedResource>));
                yield return new ValidationResult(localizer["Error_EndBeforeStart"], new[] { nameof(EndAt) });
            }
        }
    }
}
